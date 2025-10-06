using System.Reflection;
using FluentValidation;
using Loop.Aplicacao.Behaviors;
using Loop.Aplicacao.Interfaces.Mediator;
using Loop.Dominio.Interfaces;
using Loop.Infra.Data.Persistencia.Contexto;
using Loop.Infra.Data.Persistencia.Repositorios;
using Loop.Infra.IoC.Services;
using Loop.Infra.ServicosExternos.Servicos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Registrar a implementação do Mediator
builder.Services.AddScoped<IMediator, Mediator>();
builder.Services.AddScoped<IAutenticacaoExternaServico, SectiAutenticacaoServico>();
// 2. Registrar todos os Command Handlers e Notification Handlers
builder.Services.Scan(scan => scan
    .FromAssemblies(Assembly.Load("Loop.Aplicacao"))
    .AddClasses(classes => classes.AssignableTo(typeof(IRequestHandler<,>)))
    .AsImplementedInterfaces()
    .WithTransientLifetime());
// (Adicione outro .Scan para INotificationHandler se for usar)

// 3. Registrar todos os Validadores do FluentValidation
builder.Services.AddValidatorsFromAssembly(Assembly.Load("Loop.Aplicacao"));

// 4. Registrar o Pipeline Behavior
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddScoped<IAdminRepositorio, AdminRepositorio>();
builder.Services.AddScoped<IGestorRepositorio, GestorRepositorio>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<LoopContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast")
    .WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}