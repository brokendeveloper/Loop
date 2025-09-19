namespace Loop.Dominio.Enums;

/// <summary>
/// Enumeração que representa os possíveis status de um ajuste.
/// Utilizada para indicar em que etapa do processo o ajuste se encontra.
/// </summary>
public enum StatusAjuste
{
    /// <summary>
    /// O ajuste foi criado, mas ainda não foi analisado ou aprovado.
    /// Indica que está aguardando uma ação.
    /// </summary>
    Pendente,

    /// <summary>
    /// O ajuste foi analisado e aprovado.
    /// Indica que está autorizado a seguir para as próximas etapas.
    /// </summary>
    Aprovado,

    /// <summary>
    /// O ajuste foi analisado e reprovado.
    /// Indica que não será processado ou aceito.
    /// </summary>
    Reprovado
}
