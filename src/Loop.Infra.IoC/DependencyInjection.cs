using System.Reflection;
using Loop.Aplicacao.Behaviors;
using Loop.Aplicacao.Interfaces.Mediator;
using Loop.Dominio.Interfaces;
using Loop.Infra.Data.Persistencia.Contexto;
using Loop.Infra.Data.Persistencia.Repositorios;
using Loop.Infra.IoC.Services;
using Loop.Infra.ServicosExternos.Servicos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Loop.Infra.IoC;

public static class ServicesContainer
{
    public static IServiceCollection AddServiceCollection(this IServiceCollection services,
        IConfiguration configuration)
    {
// Database Context
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContextPool<LoopContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsqlOptions => npgsqlOptions.EnableRetryOnFailure()));
        
        // 1. Registrar a implementação do Mediator
        services.AddScoped<IMediator, Mediator>();
        services.AddScoped<IAutenticacaoExternaServico, SectiAutenticacaoServico>();
// 2. Registrar todos os Command Handlers e Notification Handlers
        

// 4. Registrar o Pipeline Behavior
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddScoped<IAdminRepositorio, AdminRepositorio>();
        services.AddScoped<IGestorRepositorio, GestorRepositorio>();

        return services;
    }
}