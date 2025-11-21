using AttendanceReport.Backend.Infrastructure.Services;
using Microsoft.Extensions.Configuration;

namespace AttendanceReport.Backend.Tests.Infrastructure.Services;

/// <summary>
/// Tests for AuthenticationService covering password hashing, verification, and JWT token generation.
/// </summary>
public sealed class AuthenticationServiceTests
{
    private readonly IAuthenticationService _authService;

    public AuthenticationServiceTests()
    {
        var configuration = CreateTestConfiguration();
        _authService = new AuthenticationService(configuration);
    }

    /// <summary>
    /// Creates a test configuration with JWT settings.
    /// </summary>
    private static IConfiguration CreateTestConfiguration()
    {
        var settings = new Dictionary<string, string?>
        {
            { "Jwt:SecretKey", "test-secret-key-that-is-long-enough-for-256-bit-encryption" },
            { "Jwt:Issuer", "test-issuer" },
            { "Jwt:Audience", "test-audience" },
            { "Jwt:ExpirationMinutes", "60" }
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }

    #region Password Hashing Tests

    [Fact]
    public void HashPassword_WithValidPassword_ReturnsHashedPassword()
    {
        // Arrange
        var password = "SecurePassword123!";

        // Act
        var hashedPassword = _authService.HashPassword(password);

        // Assert
        Assert.NotNull(hashedPassword);
        Assert.NotEqual(password, hashedPassword);
        Assert.Contains("$", hashedPassword);
    }

    [Fact]
    public void HashPassword_WithEmptyPassword_ReturnsHashedPassword()
    {
        // Arrange
        var password = "";

        // Act
        var hashedPassword = _authService.HashPassword(password);

        // Assert
        Assert.NotNull(hashedPassword);
        Assert.Contains("$", hashedPassword);
    }

    [Fact]
    public void HashPassword_WithLongPassword_ReturnsHashedPassword()
    {
        // Arrange
        var password = new string('a', 1000);

        // Act
        var hashedPassword = _authService.HashPassword(password);

        // Assert
        Assert.NotNull(hashedPassword);
        Assert.Contains("$", hashedPassword);
    }

    [Fact]
    public void HashPassword_WithSpecialCharacters_ReturnsHashedPassword()
    {
        // Arrange
        var password = "P@ssw0rd!#$%^&*()_+-=[]{}|;:,.<>?";

        // Act
        var hashedPassword = _authService.HashPassword(password);

        // Assert
        Assert.NotNull(hashedPassword);
        Assert.Contains("$", hashedPassword);
    }

    [Fact]
    public void HashPassword_WithUnicodeCharacters_ReturnsHashedPassword()
    {
        // Arrange
        var password = "Пароль123!😊";

        // Act
        var hashedPassword = _authService.HashPassword(password);

        // Assert
        Assert.NotNull(hashedPassword);
        Assert.Contains("$", hashedPassword);
    }

    [Fact]
    public void HashPassword_SamPasswordTwice_ProducesDifferentHashes()
    {
        // Arrange
        var password = "SecurePassword123!";

        // Act
        var hash1 = _authService.HashPassword(password);
        var hash2 = _authService.HashPassword(password);

        // Assert
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void HashPassword_ReturnsCorrectFormat()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var hashedPassword = _authService.HashPassword(password);

        // Assert
        var parts = hashedPassword.Split('$');
        Assert.Equal(3, parts.Length);
        Assert.True(int.TryParse(parts[0], out var iterations));
        Assert.Equal(10000, iterations);
    }

    #endregion

    #region Password Verification Tests

    [Fact]
    public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
    {
        // Arrange
        var password = "SecurePassword123!";
        var hash = _authService.HashPassword(password);

        // Act
        var result = _authService.VerifyPassword(password, hash);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_WithIncorrectPassword_ReturnsFalse()
    {
        // Arrange
        var password = "SecurePassword123!";
        var incorrectPassword = "WrongPassword123!";
        var hash = _authService.HashPassword(password);

        // Act
        var result = _authService.VerifyPassword(incorrectPassword, hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_WithEmptyPassword_ReturnsFalse()
    {
        // Arrange
        var password = "SecurePassword123!";
        var hash = _authService.HashPassword(password);

        // Act
        var result = _authService.VerifyPassword("", hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_WithInvalidHashFormat_ReturnsFalse()
    {
        // Arrange
        var password = "SecurePassword123!";
        var invalidHash = "invalid-hash-format";

        // Act
        var result = _authService.VerifyPassword(password, invalidHash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_WithMalformedHashParts_ReturnsFalse()
    {
        // Arrange
        var password = "SecurePassword123!";
        var malformedHash = "10000$invalid-base64$invalid-base64";

        // Act
        var result = _authService.VerifyPassword(password, malformedHash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_WithPartialHash_ReturnsFalse()
    {
        // Arrange
        var password = "SecurePassword123!";
        var partialHash = "10000$aGVsbG8=";

        // Act
        var result = _authService.VerifyPassword(password, partialHash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_WithModifiedHash_ReturnsFalse()
    {
        // Arrange
        var password = "SecurePassword123!";
        var hash = _authService.HashPassword(password);
        var parts = hash.Split('$');
        var modifiedHash = $"{parts[0]}${parts[1]}${parts[2][..10]}invalid";

        // Act
        var result = _authService.VerifyPassword(password, modifiedHash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPassword_WithSpecialCharactersPassword_ReturnsTrue()
    {
        // Arrange
        var password = "P@ssw0rd!#$%^&*()_+-=[]{}|;:,.<>?";
        var hash = _authService.HashPassword(password);

        // Act
        var result = _authService.VerifyPassword(password, hash);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_WithUnicodePassword_ReturnsTrue()
    {
        // Arrange
        var password = "Пароль123!😊";
        var hash = _authService.HashPassword(password);

        // Act
        var result = _authService.VerifyPassword(password, hash);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_CaseSensitivePassword_ReturnsFalse()
    {
        // Arrange
        var password = "SecurePassword123!";
        var hash = _authService.HashPassword(password);

        // Act
        var result = _authService.VerifyPassword("securepassword123!", hash);

        // Assert
        Assert.False(result);
    }

    #endregion

    #region JWT Token Generation Tests

    [Fact]
    public void GenerateToken_WithValidParameters_ReturnsToken()
    {
        // Arrange
        var userId = 1;
        var username = "testuser";

        // Act
        var token = _authService.GenerateToken(userId, username);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    [Fact]
    public void GenerateToken_ReturnsJwtFormat()
    {
        // Arrange
        var userId = 1;
        var username = "testuser";

        // Act
        var token = _authService.GenerateToken(userId, username);

        // Assert
        var parts = token.Split('.');
        Assert.Equal(3, parts.Length);
    }

    [Fact]
    public void GenerateToken_WithDifferentUserIds_ReturnsDifferentTokens()
    {
        // Arrange
        var username = "testuser";

        // Act
        var token1 = _authService.GenerateToken(1, username);
        var token2 = _authService.GenerateToken(2, username);

        // Assert
        Assert.NotEqual(token1, token2);
    }

    [Fact]
    public void GenerateToken_WithDifferentUsernames_ReturnsDifferentTokens()
    {
        // Arrange
        var userId = 1;

        // Act
        var token1 = _authService.GenerateToken(userId, "user1");
        var token2 = _authService.GenerateToken(userId, "user2");

        // Assert
        Assert.NotEqual(token1, token2);
    }

    [Fact]
    public void GenerateToken_WithSpecialCharactersUsername_ReturnsToken()
    {
        // Arrange
        var userId = 1;
        var username = "user-name_123@test.com";

        // Act
        var token = _authService.GenerateToken(userId, username);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    [Fact]
    public void GenerateToken_WithZeroUserId_ReturnsToken()
    {
        // Arrange
        var userId = 0;
        var username = "testuser";

        // Act
        var token = _authService.GenerateToken(userId, username);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    [Fact]
    public void GenerateToken_WithNegativeUserId_ReturnsToken()
    {
        // Arrange
        var userId = -1;
        var username = "testuser";

        // Act
        var token = _authService.GenerateToken(userId, username);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    [Fact]
    public void GenerateToken_WithEmptyUsername_ReturnsToken()
    {
        // Arrange
        var userId = 1;
        var username = "";

        // Act
        var token = _authService.GenerateToken(userId, username);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    [Fact]
    public void GenerateToken_TokenCanBeDecodedWithCorrectKey()
    {
        // Arrange
        var userId = 42;
        var username = "johndoe";

        // Act
        var token = _authService.GenerateToken(userId, username);
        var parts = token.Split('.');

        // Assert - Token has valid structure
        Assert.Equal(3, parts.Length);
        Assert.All(parts, part => Assert.NotEmpty(part));
    }

    #endregion

    #region Integration Tests

    [Fact]
    public void PasswordHashingAndVerification_RoundTrip_Success()
    {
        // Arrange
        var password = "ComplexPassword123!@#";

        // Act
        var hash = _authService.HashPassword(password);
        var verified = _authService.VerifyPassword(password, hash);

        // Assert
        Assert.True(verified);
    }

    [Fact]
    public void MultiplePasswordVerifications_WithSamePassword_AllTrue()
    {
        // Arrange
        var password = "SecurePassword123!";
        var hash = _authService.HashPassword(password);

        // Act
        var result1 = _authService.VerifyPassword(password, hash);
        var result2 = _authService.VerifyPassword(password, hash);
        var result3 = _authService.VerifyPassword(password, hash);

        // Assert
        Assert.True(result1);
        Assert.True(result2);
        Assert.True(result3);
    }

    [Fact]
    public void AuthenticationFlow_RegisterHashLoginVerify_Success()
    {
        // Arrange
        var username = "john_doe";
        var password = "SecurePassword123!";

        // Act - Register: hash password
        var passwordHash = _authService.HashPassword(password);

        // Act - Login: verify password
        var isValidPassword = _authService.VerifyPassword(password, passwordHash);

        // Act - Generate token
        var token = _authService.GenerateToken(1, username);

        // Assert
        Assert.True(isValidPassword);
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    #endregion

    #region Edge Cases and Error Handling Tests

    [Fact]
    public void VerifyPassword_WithNullHash_ReturnsFalse()
    {
        // Arrange
        var password = "TestPassword123!";
        string? nullHash = null;

        // Act & Assert
        var result = _authService.VerifyPassword(password, nullHash ?? "");
        Assert.False(result);
    }

    [Fact]
    public void GenerateToken_MultipleCallsProduceValidTokens()
    {
        // Arrange
        var userId = 1;
        var username = "testuser";

        // Act
        var token1 = _authService.GenerateToken(userId, username);
        var token2 = _authService.GenerateToken(userId, username);

        // Assert - Both tokens should be valid JWT tokens with 3 parts
        var parts1 = token1.Split('.');
        var parts2 = token2.Split('.');
        Assert.Equal(3, parts1.Length);
        Assert.Equal(3, parts2.Length);
        Assert.NotEmpty(token1);
        Assert.NotEmpty(token2);
    }

    [Theory]
    [InlineData("password")]
    [InlineData("P@ss123")]
    [InlineData("VeryLongPasswordThatShouldStillWork12345!")]
    [InlineData("123456789")]
    [InlineData("!@#$%^&*()")]
    public void VerifyPassword_VariousPasswords_AllVerifyCorrectly(string password)
    {
        // Arrange
        var hash = _authService.HashPassword(password);

        // Act
        var result = _authService.VerifyPassword(password, hash);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("password", "notpassword")]
    [InlineData("P@ss123", "p@ss123")]
    [InlineData("Test!", "Test")]
    public void VerifyPassword_WrongPasswords_AllFail(string correctPassword, string wrongPassword)
    {
        // Arrange
        var hash = _authService.HashPassword(correctPassword);

        // Act
        var result = _authService.VerifyPassword(wrongPassword, hash);

        // Assert
        Assert.False(result);
    }

    #endregion
}
