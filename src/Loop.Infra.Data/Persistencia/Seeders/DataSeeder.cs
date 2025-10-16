
using System.Threading.Tasks;
using Loop.Dominio.Entidades;
using Loop.Infra.Data.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Loop.Infra.Data.Persistencia.Seeders;

/// <summary>
/// Responsável por inserir dados iniciais no banco de dados relacionados ao módulo \"Loop\".
/// </summary>
/// <remarks>
/// Objetivo:
/// - Garantir que dados essenciais (ex.: usuário administrador inicial) existam após a aplicação ser
///   provisionada ou atualizada.
///
/// Principais responsabilidades e justificativas:
/// - Executar migrações pendentes antes de inserir dados para garantir que o esquema exista e seja compatível
///   com os dados que serão gravados (<see cref="DbContext.Database.MigrateAsync"/>).
/// - Tornar a operação idempotente: verificar a existência dos registros antes de inserir para evitar duplicação.
/// - Ler valores de configuração para não hardcodear credenciais ou dados sensíveis no código-fonte.
/// - Não conter regras de negócio: o propósito é apenas garantir dados mínimos de infraestrutura.
/// </remarks>
public class DataSeeder
{
    private readonly LoopContext _context;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Cria uma instância do seeder com as dependências necessárias.
    /// </summary>
    /// <param name="context">
    /// Contexto do Entity Framework Core (<see cref="LoopContext"/>).
    /// Injetado para executar migrações e operações de persistência.
    /// </param>
    /// <param name="configuration">
    /// Fonte de configuração (<see cref="IConfiguration"/>), usada para obter os valores do administrador inicial.
    /// </param>
    /// <remarks>
    /// Justificativa:
    /// - Receber dependências via injeção de dependência facilita testes e mantém responsabilidades separadas.
    /// </remarks>
    public DataSeeder(LoopContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    /// <summary>
    /// Garante que exista um administrador inicial no banco de dados.
    /// </summary>
    /// <returns>Tarefa assíncrona que representa a operação de seeding.</returns>
    /// <remarks>
    /// Passos executados e razões:
    /// 1. Executa <c>Database.MigrateAsync()</c> para aplicar migrações pendentes — assim o esquema estará correto.
    /// 2. Verifica se já existem administradores com <c>AnyAsync()</c> para evitar inserções duplicadas (idempotência).
    /// 3. Lê os dados do administrador na seção de configuração \"InitialAdmin\" para separar os valores do código.
    /// 4. Cria a entidade <see cref="Admin"/>, adiciona ao contexto e persiste com <c>SaveChangesAsync()</c>.
    ///
    /// Observações:
    /// - Este método é deliberadamente simples: não faz validações de domínio complexas. Qualquer lógica adicional
    ///   deve estar no domínio ou no fluxo que chama este seeder.
    /// - Exceções relacionadas a banco (ex.: <c>DbUpdateException</c>) não são capturadas aqui por opção; o chamador
    ///   deve decidir como tratá-las (logs, retry, etc.).
    /// </remarks>
    public async Task SeedInitialAdminAsync()
    {
        // 1. Aplica migrações pendentes.
        //    Justificativa: garante que o esquema do banco esteja atualizado antes de inserir dados que dependam dele.
        await _context.Database.MigrateAsync();

        // 2. Verificação de existência para tornar a operação idempotente.
        //    Justificativa: evita inserir múltiplos administradores iniciais em execuções repetidas.
        if (!await _context.Admins.AnyAsync())
        {
            // 3. Leitura da seção de configuração que contém os dados do administrador inicial.
            //    Justificativa: mantém as credenciais/configurações fora do código-fonte e facilita alterações por ambiente.
            var adminSection = _configuration.GetSection("InitialAdmin");

            // 4. Construção explícita da entidade usando parâmetros nomeados para clareza.
            //    Justificativa: facilita leitura do código e evita confusões com ordem de parâmetros.
            var primeiroAdmin = new Admin(
                nome: adminSection["Nome"],
                email: adminSection["Email"],
                idExterno: adminSection["IdExterno"]
            );

            // 5. Adiciona e persiste a entidade.
            //    Justificativa: SaveChangesAsync garante que a inserção seja enviada ao banco de forma transacional pelo EF Core.
            await _context.Admins.AddAsync(primeiroAdmin);
            await _context.SaveChangesAsync();
        }
    }
}