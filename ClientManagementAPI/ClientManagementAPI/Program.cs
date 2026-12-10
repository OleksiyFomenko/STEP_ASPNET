using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Filters;
using ClientManagementAPI.Middleware;
using ClientManagementAPI.Profiles;
using ClientManagementAPI.Repository.Interfaces;
using ClientManagementAPI.Repository;
using ClientManagementAPI.Services;
using ClientManagementAPI.Services.Interfaces;
using ClientManagementAPI.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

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
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.Use(async (context, next) =>
{
    var ip = context.Connection.RemoteIpAddress;
    await next();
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

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }