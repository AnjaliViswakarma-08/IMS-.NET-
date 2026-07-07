using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using IMS.Data;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Mappings;
using IMS.Middleware;
using IMS.Models;
using IMS.Repositories;
using IMS.Services;
using IMS.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;
using dotenv.net;

// Load environment variables from .env file
DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

// Controllers & validation
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestDtoValidator>();
builder.Services.AddAutoMapper(typeof(InventoryProfile));

// Load secrets from Environment
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
    ?? throw new InvalidOperationException("DB_CONNECTION_STRING environment variable is missing.");

builder.Services.Configure<JwtOptions>(options =>
{
    options.Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "IMS";
    options.Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "IMS";
    options.Key = Environment.GetEnvironmentVariable("JWT_KEY") ?? "IMS_SUPER_SECRET_KEY_CHANGE_ME_1234567890";
    options.ExpiryMinutes = int.TryParse(Environment.GetEnvironmentVariable("JWT_EXPIRY_MINUTES"), out var exp) ? exp : 60;
});

builder.Services.Configure<SmtpOptions>(options =>
{
    options.Host = Environment.GetEnvironmentVariable("SMTP_HOST") ?? "smtp.gmail.com";
    options.Port = int.TryParse(Environment.GetEnvironmentVariable("SMTP_PORT"), out var port) ? port : 587;
    options.Username = Environment.GetEnvironmentVariable("SMTP_USERNAME") ?? string.Empty;
    options.Password = Environment.GetEnvironmentVariable("SMTP_PASSWORD") ?? string.Empty;
});

// AppDbContext (Central Platform DB)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Multi-tenant DB provisioning & scoped contexts
builder.Services.AddSingleton(new TenantDbContextFactory(connectionString));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<TenantDbContext>(sp =>
{
    var httpContext = sp.GetRequiredService<IHttpContextAccessor>().HttpContext;
    if (httpContext != null && httpContext.Items.TryGetValue("TenantDbContext", out var obj) && obj is TenantDbContext tenantDb)
    {
        return tenantDb;
    }
    // Return a dummy context or throw if not in context
    throw new InvalidOperationException("TenantDbContext is not resolved in HttpContext items. Make sure you are calling an inventory endpoint with the X-Shop-Id header.");
});

builder.Services.AddScoped<ShopContext>();

// DI Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IShopRepository, ShopRepository>();
builder.Services.AddScoped<IStaffRepository, StaffRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IReportingRepository, ReportingRepository>();

// DI Services
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<IActivityLogService, ActivityLogService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IReportingService, ReportingService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Auth (JWT Bearer Authentication)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var key = Environment.GetEnvironmentVariable("JWT_KEY") ?? "IMS_SUPER_SECRET_KEY_CHANGE_ME_1234567890";
        var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "IMS";
        var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "IMS";

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Swagger configuration with Bearer token authentication
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Inventory Management System API",
        Version = "v1",
        Description = "Multi-Tenant Inventory Management System with isolated databases, OTP registration, and RBAC."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter the JWT token in the format: Bearer {token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Run migrations and platform seed data
await DbInitializer.InitializeAsync(app.Services);

// Global Exception handler
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Tenant middleware resolves active shop context & switches isolated DB
app.UseMiddleware<TenantMiddleware>();

app.MapControllers();

app.Run();
