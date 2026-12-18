using ClientManagementAPI.Configuration;
using ClientManagementAPI.CQRS.Behaviors;
using ClientManagementAPI.CQRS.Commands;
using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Filters;
using ClientManagementAPI.Middleware;
using ClientManagementAPI.Models;
using ClientManagementAPI.Profiles;
using ClientManagementAPI.Repository;
using ClientManagementAPI.Repository.Interfaces;
using ClientManagementAPI.Services;
using ClientManagementAPI.Services.Interfaces;
using ClientManagementAPI.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;



var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Налаштування пароля
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        // Налаштування користувача
        options.User.RequireUniqueEmail = true;

        // Налаштування блокування
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);

        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IScopedService, ScopedService>();

var jwtSecret = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException(
        "JWT Secret is not configured.");

// JWT Settings
builder.Services
    .AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .Validate(
        settings => !string.IsNullOrWhiteSpace(settings.Issuer),
        "JWT Issuer is required."
    )
    .Validate(
        settings => !string.IsNullOrWhiteSpace(settings.Audience),
        "JWT Audience is required."
    )
    .Validate(
        settings => settings.SecretKey.Length >= 32,
        "JWT Secret must contain at least 32 characters."
    )
    .Validate(
        settings => settings.ExpirationMinutes > 0,
        "JWT expiration must be greater than zero."
    )
    .ValidateOnStart();


// JWT Service
builder.Services.AddScoped<JwtService>();

// Authentication
var jwtSettings = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>()!;

var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })

      .AddJwtBearer(options =>
      {
          options.TokenValidationParameters =
              new TokenValidationParameters
              {
                  ValidateIssuer = true,
                  ValidateAudience = true,
                  ValidateLifetime = true,
                  ValidateIssuerSigningKey = true,

                  ValidIssuer =
                      builder.Configuration["Jwt:Issuer"],

                  ValidAudience =
                      builder.Configuration["Jwt:Audience"],

                  IssuerSigningKey =
                      new SymmetricSecurityKey(
                          Encoding.UTF8.GetBytes(jwtSecret)
                      ),

                  ClockSkew = TimeSpan.Zero
              };
      });


builder.Services.AddValidatorsFromAssembly(
    typeof(Program).Assembly
);

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(CreateClientCommand).Assembly);

    cfg.RegisterServicesFromAssembly(
            typeof(Program).Assembly
        );

    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));

});


builder.Services.AddTransient<ITransientService, TransientService>();

builder.Services.AddScoped<IScopedService, ScopedService>();

builder.Services.AddSingleton<ISingletonService, SingletonService>();

builder.Services.AddScoped<IClientsRepository, ClientsRepository>();
builder.Services.AddScoped<IClientsService, ClientsService>();
builder.Services.AddScoped<IFileService, FileService>();

builder.Services.AddScoped<IValidator<ClientCreateDto>, ClientCreateDtoValidator>();
builder.Services.AddScoped<ValidationFilter<ClientCreateDto>>();


builder.Services.AddAutoMapper(
    cfg => { },
    typeof(ClientsProfile)
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введіть JWT токен"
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

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ReadClients", policy =>
    {
        policy.RequireRole(
            "User",
            "Manager",
            "Admin");
    });

    options.AddPolicy("ManageClients", policy =>
    {
        policy.RequireRole(
            "Manager",
            "Admin");
    });

    options.AddPolicy("DeleteClients", policy =>
    {
        policy.RequireRole("Admin");
    });

    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireRole("Admin");
    });
});

var app = builder.Build();


app.Use(async (context, next) =>
{
    var ip = context.Connection.RemoteIpAddress;
    await next();
});

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    await IdentitySeeder.SeedRolesAsync(services);
    //await IdentitySeeder.SeedAdminAsync(services);
}

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate =
        "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";

    options.GetLevel = (httpContext, elapsed, exception) =>
    {
        if (exception != null)
        {
            return Serilog.Events.LogEventLevel.Error;
        }

        if (httpContext.Response.StatusCode >= 500)
        {
            return Serilog.Events.LogEventLevel.Error;
        }

        if (httpContext.Response.StatusCode >= 400)
        {
            return Serilog.Events.LogEventLevel.Warning;
        }

        return Serilog.Events.LogEventLevel.Information;
    };
});


app.UseMiddleware<RequestIdMiddleware>();
//app.UseMiddleware<ExceptionMiddleware>();
app.UseExceptionHandler();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }