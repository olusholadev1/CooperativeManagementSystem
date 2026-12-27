using Serilog;
using System.Text;
using System.Security.Claims;
using CooperativeManagementSystem.API.Authorization;
using CooperativeManagementSystem.API.Data;
using CooperativeManagementSystem.API.Interfaces;
using CooperativeManagementSystem.API.Middleware;
using CooperativeManagementSystem.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30)
    .CreateLogger();

builder.Host.UseSerilog();

// Register application services
builder.Services.AddControllers();

builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<ILoanCalculationService, LoanCalculationService>();

// Configure JWT settings
var jwtSettings = builder.Configuration.GetSection("JwtSettings");

var secretKey = jwtSettings["SecretKey"];
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];

// Validate JWT configuration
if (string.IsNullOrWhiteSpace(secretKey) ||
    Encoding.UTF8.GetByteCount(secretKey) < 32)
{
    throw new InvalidOperationException(
        "JWT SecretKey must contain at least 32 bytes.");
}

if (string.IsNullOrWhiteSpace(issuer) ||
    string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException(
        "JWT Issuer or Audience is missing.");
}

// Register JWT authentication
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateLifetime = true,
                RoleClaimType = ClaimTypes.Role,

                ValidateIssuerSigningKey = true,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(secretKey)),

                ClockSkew = TimeSpan.Zero
            };
    });


// Register authorization handlers
builder.Services.AddScoped<IAuthorizationHandler, LoanApprovalHandler>();
builder.Services.AddScoped<IAuthorizationHandler, SameMemberHandler>();
builder.Services.AddScoped<IAuthorizationHandler, SameLoanHandler>();

// Register authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("MemberAccess", policy =>
        policy.RequireRole("Member", "Admin"));

    options.AddPolicy("LoanManagement", policy =>
        policy.RequireRole("LoanOfficer", "Admin"));

    options.AddPolicy("RepaymentManagement", policy =>
        policy.RequireRole("Accountant", "Admin"));

    options.AddPolicy("Administration", policy =>
        policy.RequireRole("Admin"));

    options.AddPolicy("LoanApproval", policy =>
    {
        policy.Requirements.Add(new LoanApprovalRequirement());
    });
});


// Configure Swagger and JWT authentication
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// Register database connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Build application
var app = builder.Build();


// TEMPORARY DATABASE CONNECTION TEST
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    try
    {
        var canConnect = await dbContext.Database.CanConnectAsync();

        Console.WriteLine(
            $"DATABASE CONNECTION SUCCESSFUL: {canConnect}");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"DATABASE CONNECTION FAILED: {ex}");
    }
}

// Register exception handling middleware
app.UseMiddleware<ExceptionMiddleware>();

// Configure Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure HTTP request pipeline
app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

