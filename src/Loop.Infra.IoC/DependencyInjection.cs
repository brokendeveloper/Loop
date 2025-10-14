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
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scrutor; 

namespace Loop.Infra.IoC
{
    public static class ServicesContainer
    {
        public static IServiceCollection AddServiceCollection(this IServiceCollection services,
            IConfiguration configuration)
        {
            // --- Camada de Infraestrutura ---

            // Banco de Dados (DbContext)
            services.AddDbContextPool<LoopContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Repositórios
            services.AddScoped<IAdminRepositorio, AdminRepositorio>();
            services.AddScoped<IGestorRepositorio, GestorRepositorio>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            // Adicione os outros repositórios aqui (Estagiario, etc.)

            // Serviços Externos
            services.AddScoped<IAutenticacaoExternaServico, SectiAutenticacaoServico>();

            // --- Camada de Aplicação ---

            // Implementação do Mediator
            services.AddScoped<IMediator, Mediator>();

            // Pipeline Behavior para validação
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            // Registro automático de todos os Command Handlers (via Scrutor)
            services.Scan(scan => scan
                .FromAssemblies(Assembly.Load("Loop.Aplicacao"))
                .AddClasses(classes => classes.AssignableTo(typeof(IRequestHandler<,>)))
                .AsImplementedInterfaces()
                .WithTransientLifetime());

            // Registro automático de todos os Validadores (via FluentValidation)
            services.AddValidatorsFromAssembly(Assembly.Load("Loop.Aplicacao"), ServiceLifetime.Transient);
            
            return services;
        }
    }
}