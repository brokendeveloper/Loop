using System;
using System.Collections.Generic;
using Loop.Dominio.Base;
using Loop.Dominio.Enums;
using Loop.Dominio.Exceptions;

namespace Loop.Dominio.Entidades
{
    /// <summary>
    /// Representa um gestor dentro do sistema.
    /// </summary>
    /// <remarks>
    /// Um gestor é um usuário responsável por supervisionar estagiários e está sempre associado a um administrador.
    /// Esta classe encapsula dados pessoais e relações (Admin, Estagiarios) e protege invariantes do domínio através
    /// de validações explícitas no construtor e nos métodos de negócio.
    ///
    /// Justificativa geral:
    /// - Validar no construtor garante que nenhuma instância inválida exista na memória.
    /// - Encapsular a coleção de estagiários impede modificações externas não controladas, preservando integridade.
    /// - Atualizar a propriedade DataAtualizacao ao alterar informações permite auditoria e sincronização.
    /// </remarks>
    public class Gestor : EntidadeBase
    {
        #region Propriedades

        /// <summary>
        /// Nome completo do gestor.
        /// </summary>
        /// <value>Não pode ser nulo, vazio ou somente espaços em branco.</value>
        /// <remarks>
        /// Justificativa: o nome é campo de identidade exibido em interfaces e relatórios; sem ele a entidade perde significado.
        /// </remarks>
        public string Nome { get; private set; }

        /// <summary>
        /// Endereço de e\-mail do gestor.
        /// </summary>
        /// <value>Não pode ser nulo, vazio ou somente espaços em branco.</value>
        /// <remarks>
        /// Justificativa: e\-mail é usado para comunicação e integração; validações adicionais (formato) podem ser feitas em camadas superiores.
        /// </remarks>
        public string Email { get; private set; }

        /// <summary>
        /// Identificador externo usado em integrações com sistemas externos.
        /// </summary>
        /// <value>Não pode ser nulo, vazio ou somente espaços em branco.</value>
        /// <remarks>
        /// Justificativa: manter um id externo consistente evita inconsistências em sincronizações com serviços terceiros.
        /// </remarks>
        public string IdExterno { get; private set; }

        /// <summary>
        /// Setor ao qual o gestor pertence.
        /// </summary>
        /// <value>Não pode ser nulo, vazio ou somente espaços em branco.</value>
        /// <remarks>
        /// Justificativa: permite segmentação e autorização por área; é importante para regras de negócio e relatórios.
        /// </remarks>
        public string Setor { get; private set; }

        /// <summary>
        /// Status atual do gestor (por exemplo, Ativo ou Inativo).
        /// </summary>
        /// <remarks>
        /// Justificativa: controla acesso e visibilidade no sistema sem excluir dados históricos.
        /// </remarks>
        public StatusUsuario Status { get; private set; }

        #endregion

        #region Relacionamentos

        /// <summary>
        /// Identificador do administrador responsável por este gestor.
        /// </summary>
        /// <value>Deve ser inteiro positivo.</value>
        /// <remarks>
        /// Justificativa: garante rastreabilidade e responsabilidades entre gestores e administradores.
        /// </remarks>
        public int AdminId { get; private set; }

        /// <summary>
        /// Referência ao objeto <see cref="Admin"/> associado.
        /// </summary>
        /// <remarks>
        /// Carregado por ORMs quando necessário; pode ser nulo até o relacionamento ser resolvido.
        /// </remarks>
        public virtual Admin Admin { get; private set; }

        /// <summary>
        /// Armazena internamente os estagiários gerenciados por este gestor.
        /// </summary>
        /// <remarks>
        /// Campo privado para impedir modificações diretas de coleções externas e preservar invariantes da classe.
        /// </remarks>
        private readonly List<Estagiario> _estagiarios = new();

        /// <summary>
        /// Coleção somente leitura de estagiários vinculados ao gestor.
        /// </summary>
        /// <remarks>
        /// Expor apenas uma visão somente leitura garante que qualquer modificação passe por métodos de domínio,
        /// que podem aplicar validações e regras adicionais.
        /// </remarks>
        public IReadOnlyCollection<Estagiario> Estagiarios => _estagiarios.AsReadOnly();

        #endregion

        #region Construtores

        /// <summary>
        /// Construtor privado usado apenas por mecanismos de persistência (ORMs) e serializadores.
        /// </summary>
        /// <remarks>
        /// Justificativa: evita criação de instâncias sem validação pela API pública, mas permite reconstrução pelo ORM.
        /// </remarks>
        private Gestor() { }

        /// <summary>
        /// Cria uma nova instância de <see cref="Gestor"/> com os dados obrigatórios.
        /// </summary>
        /// <param name="nome">Nome completo do gestor. Obrigatório.</param>
        /// <param name="email">E\-mail do gestor. Obrigatório.</param>
        /// <param name="idExterno">Identificador externo para integrações. Obrigatório.</param>
        /// <param name="setor">Setor de atuação. Obrigatório.</param>
        /// <param name="adminId">Identificador do administrador responsável. Deve ser maior que zero.</param>
        /// <exception cref="ValidacaoDominioException">
        /// Lançada quando qualquer parâmetro obrigatório for nulo, vazio ou inválido.
        /// </exception>
        /// <remarks>
        /// Implementa validações imediatas para garantir que a instância criada respeite as invariantes do domínio.
        /// Define o status inicial como <see cref="StatusUsuario.Ativo"/> por convenção de negócio.
        /// </remarks>
        public Gestor(string nome, string email, string idExterno, string setor, int adminId)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ValidacaoDominioException("O campo Nome é obrigatório.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ValidacaoDominioException("O campo Email é obrigatório.");

            if (string.IsNullOrWhiteSpace(idExterno))
                throw new ValidacaoDominioException("O campo IdExterno é obrigatório.");

            if (string.IsNullOrWhiteSpace(setor))
                throw new ValidacaoDominioException("O campo Setor é obrigatório.");

            if (adminId <= 0)
                throw new ValidacaoDominioException("O campo AdminId deve ser um inteiro positivo.");

            Nome = nome;
            Email = email;
            IdExterno = idExterno;
            Setor = setor;
            AdminId = adminId;
            Status = StatusUsuario.Ativo; // Todo gestor recém-criado entra no sistema como ativo por padrão.
        }

        #endregion

        #region Métodos de Negócio

        /// <summary>
        /// Atualiza o nome e o setor do gestor quando houver mudanças reais.
        /// </summary>
        /// <param name="novoNome">Novo nome. Obrigatório e diferente do atual para aplicar alteração.</param>
        /// <param name="novoSetor">Novo setor. Obrigatório e diferente do atual para aplicar alteração.</param>
        /// <exception cref="ValidacaoDominioException">
        /// Lançada quando algum parâmetro obrigatório for nulo, vazio ou composto apenas por espaços.
        /// </exception>
        /// <remarks>
        /// Comportamento:
        /// - Se ambos os valores forem iguais aos atuais, o método retorna sem alterar nada (evita escrita desnecessária).
        /// - Se algum valor for inválido, lança exceção para impedir a criação de estado inconsistente.
        /// - Em caso de alteração efetiva, atualiza a propriedade DataAtualizacao para marcação temporal.
        /// </remarks>
        public void AtualizarInformacoes(string novoNome, string novoSetor)
        {
            // Saída rápida: evita alterações e gravações desnecessárias quando não há mudança real.
            if (Nome.Equals(novoNome) && Setor.Equals(novoSetor))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(novoNome))
            {
                throw new ValidacaoDominioException("O campo Nome é obrigatório");
            }

            if (string.IsNullOrWhiteSpace(novoSetor))
            {
                throw new ValidacaoDominioException("O campo Setor é obrigatório");
            }

            // Atribuições que alteram o estado da entidade; atualizamos também o carimbo temporal.
            Nome = novoNome;
            Setor = novoSetor;
            DataAtualizacao = DateTimeOffset.UtcNow;
        }

        #endregion
    }
}