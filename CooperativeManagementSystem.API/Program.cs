
using System.Text;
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
using System.Security.Claims;
var builder = WebApplication.CreateBuilder(args);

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

// Register authorization

// Register authorization policies
builder.Services.AddScoped<IAuthorizationHandler, LoanApprovalHandler>();
builder.Services.AddAuthorization(options =>
{
    // Members and administrators can access member operations
    options.AddPolicy("MemberAccess", policy =>
        policy.RequireRole("Member", "Admin"));

    // Loan officers and administrators can manage loans
    options.AddPolicy("LoanManagement", policy =>
        policy.RequireRole("LoanOfficer", "Admin"));

    // Accountants and administrators can manage repayments
    options.AddPolicy("RepaymentManagement", policy =>
        policy.RequireRole("Accountant", "Admin"));

    // Only administrators can access administrative operations
    options.AddPolicy("Administration", policy =>
        policy.RequireRole("Admin"));
    // Custom loan approval authorization
    options.AddPolicy("LoanApproval", policy =>
    {
        policy.Requirements.Add(new LoanApprovalRequirement());
    });
});





// Configure Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // Register JWT Bearer authentication
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter your JWT token."
    });

    // Apply the authentication requirement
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
