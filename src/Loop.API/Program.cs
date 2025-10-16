
using System.Reflection;
using Loop.Infra.Data.Persistencia.Contexto;
using Loop.Infra.Data.Persistencia.Seeders;
using Loop.Infra.IoC;
using Loop.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// --- SEÇÃO DE REGISTRO DE SERVIÇOS ---
builder.Services.AddControllers(); // Registro da camada de Apresentação
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    options.IncludeXmlComments(xmlPath);
} );

// Chamada única para registrar todas as outras camadas (Aplicação, Infra, etc.)
builder.Services.AddServiceCollection(builder.Configuration);

// --- FIM DA SEÇÃO DE REGISTRO ---

var app = builder.Build();

// --- SEÇÃO DE EXECUÇÃO E PIPELINE ---
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
// Tarefas de Inicialização (Migrations e Seeder)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<LoopContext>();
    var configuration = services.GetRequiredService<IConfiguration>();
    
    // Roda o nosso seeder para criar o Admin, se necessário
    var seeder = new DataSeeder(context, configuration);
    await seeder.SeedInitialAdminAsync();
}

// Configuração do Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
//app.UseAuthorization(); // Adicionaremos isso mais tarde
app.MapControllers(); // Mapeia para os nossos Controllers (ex: AdminController)

app.Run();
// --- FIM DA SEÇÃO DE EXECUÇÃO ---