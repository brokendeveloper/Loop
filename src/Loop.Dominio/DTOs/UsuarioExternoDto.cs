// -----------------------------------------------------------------------------
//  UsuarioExternoDto.cs
// -----------------------------------------------------------------------------
//  Este arquivo define a classe UsuarioExternoDto, utilizada para transportar
//  informações básicas de um usuário externo no sistema Loop. A classe segue o
//  padrão DTO (Data Transfer Object), facilitando a transferência de dados entre
//  camadas da aplicação sem expor regras de negócio ou entidades do domínio.
// -----------------------------------------------------------------------------

namespace Loop.Dominio.DTOs;

/// <summary>
/// Representa um objeto de transferência de dados (DTO) para um usuário externo.
/// 
/// <para>
/// Esta classe é utilizada para transportar informações essenciais de um usuário
/// externo entre diferentes camadas da aplicação, como APIs, serviços e repositórios.
/// O uso de DTOs promove a separação de responsabilidades, evitando o acoplamento
/// direto com entidades do domínio e facilitando a manutenção e evolução do sistema.
/// </para>
/// </summary>
public class UsuarioExternoDto
{
    /// <summary>
    /// Identificador único do usuário externo.
    /// <para>
    /// Este valor é geralmente atribuído pelo sistema de origem. É utilizado para distinguir cada
    /// usuário de forma inequívoca.
    /// </para>
    /// </summary>
    public required string Id { get; set; }

    /// <summary>
    /// Nome completo do usuário externo.
    /// <para>
    /// Este campo armazena o nome pelo qual o usuário é conhecido. É importante para
    /// exibição em interfaces, geração de relatórios e identificação visual do usuário.
    /// </para>
    /// </summary>
    public required string Nome { get; set; }

    /// <summary>
    /// Endereço de e-mail do usuário externo.
    /// <para>
    /// O e-mail é utilizado para comunicação, autenticação e recuperação de senha.
    /// Deve ser único para cada usuário e seguir o formato padrão de endereços de e-mail.
    /// </para>
    /// </summary>
    public required string Email { get; set; }
}