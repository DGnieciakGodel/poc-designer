using System.Security.Cryptography;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace AttendanceReport.Backend.Infrastructure.Services;

/// <summary>
/// Provides authentication services including password hashing/verification and JWT token generation.
/// Uses PBKDF2 for password hashing with SHA256, 10,000 iterations, and 16-byte salt.
/// </summary>
public sealed class AuthenticationService : IAuthenticationService
{
    private readonly string _jwtSecretKey;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;
    private readonly int _jwtExpirationMinutes;

    /// <summary>
    /// Initializes a new instance of the AuthenticationService.
    /// </summary>
    /// <param name="configuration">Application configuration containing JWT settings.</param>
    public AuthenticationService(IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("Jwt");
        _jwtSecretKey = jwtSection["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
        _jwtIssuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("JWT Issuer not configured");
        _jwtAudience = jwtSection["Audience"] ?? throw new InvalidOperationException("JWT Audience not configured");
        _jwtExpirationMinutes = int.Parse(jwtSection["ExpirationMinutes"] ?? "60");
    }

    /// <summary>
    /// Hashes a plain-text password using PBKDF2 with SHA256.
    /// Salt: 16 bytes (128 bits), Iterations: 10,000, Derived key: 32 bytes (256 bits).
    /// </summary>
    /// <param name="password">The plain-text password to hash.</param>
    /// <returns>Hashed password in format: {iterations}${base64_salt}${base64_hash}</returns>
    public string HashPassword(string password)
    {
        const int iterations = 10000;
        const int saltLength = 16;
        const int keyLength = 32;

        // Generate random salt
        var salt = new byte[saltLength];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        // Derive key using PBKDF2
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, keyLength);

        // Return format: {iterations}${base64_salt}${base64_hash}
        return $"{iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    /// <summary>
    /// Verifies a plain-text password against a stored hash.
    /// </summary>
    /// <param name="password">The plain-text password to verify.</param>
    /// <param name="hash">The stored password hash in format: {iterations}${base64_salt}${base64_hash}</param>
    /// <returns>True if the password matches the hash; otherwise, false.</returns>
    public bool VerifyPassword(string password, string hash)
    {
        try
        {
            // Parse hash format: {iterations}${base64_salt}${base64_hash}
            var parts = hash.Split('$');
            if (parts.Length is not 3)
                return false;

            if (!int.TryParse(parts[0], out var iterations))
                return false;

            var salt = Convert.FromBase64String(parts[1]);
            var storedHash = Convert.FromBase64String(parts[2]);

            // Derive key using same parameters
            var computedHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, storedHash.Length);

            // Constant-time comparison to prevent timing attacks
            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Generates a JWT token for authenticated user.
    /// </summary>
    /// <param name="userId">The user's ID to include in the token.</param>
    /// <param name="username">The username to include in the token.</param>
    /// <returns>A JWT token string that expires based on configuration.</returns>
    public string GenerateToken(int userId, string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim("sub", userId.ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: _jwtIssuer,
            audience: _jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
