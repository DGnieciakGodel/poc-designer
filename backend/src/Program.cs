using AttendanceReport.Backend.Endpoints;
using AttendanceReport.Backend.Shared;
using FluentValidation;
using MediatR;


var builder = WebApplication.CreateBuilder(args);

// Register MediatR with all handlers and validators
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

// Configure CORS to allow frontend requests from configured origins
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendCorsPolicy", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
        else
        {
            // No origins configured - CORS effectively disabled
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});

// Register FluentValidation validators
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Register validation pipeline behavior
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));


var app = builder.Build();


// Enable CORS for frontend
app.UseCors("FrontendCorsPolicy");

// Map all endpoints
app.MapUserEndpoints();

app.Run();
