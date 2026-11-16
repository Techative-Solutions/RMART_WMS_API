using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Data.Odbc;
using System.Text;
using TEC_WMSAPI.Helper;
using TEC_WMSAPI.ServiceRegistration;
using TEC_WMSAPI.Services;

var builder = WebApplication.CreateBuilder(args);

var logDirectory = builder.Configuration.GetValue<string>("Loggings:LogDirectory");

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        path: Path.Combine(logDirectory, "app-log-.txt"), // 👈 use path from appsettings
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: null // 👈 no deletion
    )
    .CreateLogger();
var jwtSection = builder.Configuration.GetSection("JwtSettings");
var key = jwtSection["SecretKey"];
var accessTokenExpireMinutes = int.Parse(jwtSection["AccessTokenExpireMinutes"]);
var refreshTokenExpireMinutes = int.Parse(jwtSection["RefreshTokenExpireMinutes"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();


builder.Services.AddApplicationServices(builder.Configuration);

// 🔹 Register Mobile & Web User Services in DI
builder.Services.AddScoped<IMobileUserService, MobileUserService>();
builder.Services.AddScoped<IWebUserService, WebUserService>();


// 🔹 Register ODBC connection in DI
builder.Services.AddScoped<OdbcConnection>(sp =>
{
    var connectionString = builder.Configuration.GetConnectionString("HanaOdbc");
    return new OdbcConnection(connectionString);
});
builder.Services.AddSingleton<JwtHelper>();

builder.Services.AddSingleton<HanaDBHelper>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
//app.UseCors();
app.UseAuthorization();

app.MapControllers();

app.Run();
