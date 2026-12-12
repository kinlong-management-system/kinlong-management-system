using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Smart360.Api.Data;
using Smart360.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Database (Supabase Postgres) ---
builder.Services.AddDbContext<Smart360DbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Supabase"))
           .UseSnakeCaseNamingConvention());

// --- Our own services ---
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<DataScope>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IMeetingService, MeetingService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUserService, UserService>();

// --- Login with JWT tokens ---
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;   // keep claim names exactly as we wrote them ("sub", "role", "zone")
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

// --- Allow the Angular app to call this API ---
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();
var configuredOrigin = builder.Configuration["Cors:AllowedOrigin"];
if (!string.IsNullOrWhiteSpace(configuredOrigin))
{
    allowedOrigins = allowedOrigins.Append(configuredOrigin).ToArray();
}

if (allowedOrigins.Length == 0)
{
    throw new InvalidOperationException("Configure at least one CORS allowed origin.");
}

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/api/health", () => new { system = "SMART360", status = "running" });

app.Run();
