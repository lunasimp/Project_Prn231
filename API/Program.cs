using API.Models;
using API.DAO;
using API.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using API.Repositories.IRepositories;
using API.DAO.IDAO;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using API.Mappings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Mvc.Formatters;
using API.Services;

// OData EDM Model configuration function
static IEdmModel GetEdmModel()
{
    var builder = new ODataConventionModelBuilder();
    builder.EntitySet<Book>("Books");
    builder.EntitySet<Chapter>("Chapters");
    builder.EntitySet<User>("Users");
    builder.EntitySet<Category>("Categories");
    return builder.GetEdmModel();
}

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Configure Controllers with OData, XML Formatter, and Content Negotiation
builder.Services.AddControllers(options =>
{
    // Respect Accept header for Content Negotiation
    options.RespectBrowserAcceptHeader = true;
})
.AddOData(options => options
    .Select()
    .Filter()
    .OrderBy()
    .SetMaxTop(100)
    .Count()
    .AddRouteComponents("odata", GetEdmModel())
)
.AddXmlSerializerFormatters(); // Enable XML serialization
// AutoMapper configuration
builder.Services.AddAutoMapper(typeof(MappingProfile));

// JWT Authentication configuration
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"] ?? "YourSuperSecretKeyForJWTTokenGeneration12345678901234567890";
var key = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Register JWT Service
builder.Services.AddScoped<IJwtService, JwtService>();

// Session configuration (kept for backward compatibility, but JWT is primary)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// DbContext registration
builder.Services.AddDbContext<PRN221_Project_1Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("value")));
builder.Services.AddHttpClient();
// Register DAOs
builder.Services.AddScoped<IBookDao, BookDAO>();
builder.Services.AddScoped<IChapterDao, ChapterDAO>();
builder.Services.AddScoped<UserDAO>();
builder.Services.AddScoped<IProfileDao, ProfileDao>();

builder.Services.AddScoped<ICategoryDao, CategoryDAO>();
builder.Services.AddScoped<IReportDao, ReportDao>();
builder.Services.AddScoped<IStaticsDAO, StaticsDAO>();


// Register Repositories
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IChapterRepository, ChapterRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IStaticsRepository, StaticsRepository>();


// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Enable CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseSession();

app.UseCors("AllowAll");

// Authentication & Authorization middleware (must be in this order)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();