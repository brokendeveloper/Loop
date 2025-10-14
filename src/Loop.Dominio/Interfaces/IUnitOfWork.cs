namespace Loop.Dominio.Interfaces;

public interface IUnitOfWork
{
    /// <summary>
    /// Salva todas as alterações feitas nesta unidade de trabalho para o banco de dados.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelamento da operação.</param>
    /// <returns>O número de registros afetados no banco de dados.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}