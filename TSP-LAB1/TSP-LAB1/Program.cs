using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Security.Claims;
using System.Text;
using TSP_LAB1.Data;
using TSP_LAB1.Exceptions;
using TSP_LAB1.Interfaces;
using TSP_LAB1.Models;
using TSP_LAB1.Repositories;
using TSP_LAB1.Security;
using TSP_LAB1.DTOs;
using TSP_LAB1.Services;
using TSP_LAB1.Filters;
using TSP_LAB1.Utils;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddValidation();

builder.Services.Configure<RouteHandlerOptions>(options =>
{
    options.ThrowOnBadRequest = true;
});

// Centralizirana obrada iznimki
// Centralizirana obrada iznimki
builder.Services.AddExceptionHandler<RequestValidationExceptionHandler>();
builder.Services.AddExceptionHandler<ParentCategoryNotFoundExceptionHandler>();
builder.Services.AddExceptionHandler<DuplicateCategorySlugExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<ShopDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Shop")
        ?? throw new InvalidOperationException("Connection string 'Shop' nije konfiguriran.");

    options.UseNpgsql(connectionString);
});

// JWT konfiguracija
builder.Services
    .AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .Validate(options => Encoding.UTF8.GetByteCount(options.SigningKey) >= 32,
        "JWT signing key must contain at least 32 bytes.")
    .ValidateOnStart();

var jwt = builder.Configuration
    .GetRequiredSection(JwtOptions.SectionName)
    .Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT configuration is missing.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwt.SigningKey)),
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,
                ValidateAudience = true,
                ValidAudience = jwt.Audience,
                ValidateLifetime = true,
                RequireSignedTokens = true,
                RequireExpirationTime = true,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ClockSkew = TimeSpan.Zero,
                NameClaimType = "sub",
                RoleClaimType = "role"
            };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var principal = context.Principal;

                var sub = principal?.FindFirstValue("sub");
                var sid = principal?.FindFirstValue("sid");
                var version = principal?.FindFirstValue("av");
                var role = principal?.FindFirstValue("role");

                if (!Guid.TryParse(sub, out var userId)
                    || !Guid.TryParse(sid, out var sessionId)
                    || !int.TryParse(version, out var authVersion)
                    || string.IsNullOrWhiteSpace(role))
                {
                    context.Fail("Invalid token claims.");
                    return;
                }

                var db = context.HttpContext.RequestServices
                    .GetRequiredService<ShopDbContext>();

                var session = await db.UserSessions
                    .AsNoTracking()
                    .Include(s => s.User)
                    .SingleOrDefaultAsync(
                        s => s.Id == sessionId,
                        context.HttpContext.RequestAborted);

                if (session is null
                    || session.UserId != userId
                    || session.RevokedAt is not null
                    || session.ExpiresAt <= DateTimeOffset.UtcNow
                    || !session.User.IsActive
                    || session.User.AuthVersion != authVersion
                    || session.User.Role != role)
                {
                    context.Fail("Session is not valid.");
                }
            }
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("OrderOwner", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(new OrderOwnerRequirement());
    });

builder.Services.AddScoped<IAuthorizationHandler, OrderOwnerHandler>();

// Registracija repozitorija
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Registracija servisa
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Servis za kategorije - LAB2
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Utility servisi
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();

var app = builder.Build();

// Centralizirana obrada iznimki
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options.WithTitle("TSPLab1 - SecureShop API");
    });

    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<ShopDbContext>();

    // Inicijalizacija demonstracijskih podataka
    await SeedData.InitializeAsync(db);

    app.Logger.LogInformation(
        "Development seed initialization completed.");
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Kreiranje kategorije - Minimal API
app.MapPost("/api/categories", async (
    CreateCategoryRequest request,
    ICategoryService categoryService,
    CancellationToken cancellationToken) =>
{
    var category = await categoryService.CreateAsync(
        request,
        cancellationToken);

    return Results.Json(new
    {
        category.Id,
        category.Name,
        category.Slug,
        category.SortOrder,
        category.ParentCategoryId
    }, statusCode: StatusCodes.Status201Created);
})
.DisableValidation()
.AddEndpointFilter<CategoryValidationFilter>()
.RequireAuthorization(policy => policy.RequireRole("Admin"));

await app.RunAsync();