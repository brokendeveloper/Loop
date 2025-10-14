using Loop.Dominio.Base;
using Loop.Dominio.Exceptions;

namespace Loop.Dominio.Entidades
{
    /// <summary>
    /// Representa um administrador do sistema.
    /// O administrador é responsável por gerenciar usuários do tipo Gestor, controlando seu cadastro e evitando duplicidades.
    /// Herda propriedades e comportamentos básicos de <see cref="EntidadeBase"/>.
    /// </summary>
    public class Admin : EntidadeBase
    {
        #region Propriedades

        /// <summary>
        /// Obtém o nome completo do administrador.
        /// Utilizado para identificação em telas, relatórios e comunicações.
        /// </summary>
        public string Nome { get; private set; }

        /// <summary>
        /// Obtém o endereço de e-mail do administrador.
        /// Essencial para autenticação, notificações e contato.
        /// </summary>
        public string Email { get; private set; }

        /// <summary>
        /// Obtém o identificador externo do administrador.
        /// Usado para integração com sistemas externos, facilitando a interoperabilidade.
        /// </summary>
        public string IdExterno { get; private set; }

        #endregion

        #region Relacionamentos

        /// <summary>
        /// Lista interna de gestores gerenciados por este administrador.
        /// Utiliza encapsulamento para evitar alterações externas diretas, protegendo a integridade dos dados.
        /// </summary>
        private readonly List<Gestor> _gestores = new();

        /// <summary>
        /// Obtém uma coleção somente leitura dos gestores vinculados ao administrador.
        /// Garante que a lista de gestores não seja modificada fora da classe, mantendo o controle interno.
        /// </summary>
        public IReadOnlyCollection<Gestor> Gestores => _gestores.AsReadOnly();

        #endregion

        #region Construtores

        /// <summary>
        /// Construtor privado utilizado pelo Entity Framework e mecanismos de serialização.
        /// Impede a criação de instâncias sem fornecer os dados obrigatórios, garantindo a integridade do objeto.
        /// </summary>
        private Admin() {}

        /// <summary>
        /// Inicializa uma nova instância da classe <see cref="Admin"/> com os dados obrigatórios.
        /// </summary>
        /// <param name="nome">Nome completo do administrador.</param>
        /// <param name="email">Endereço de e-mail do administrador.</param>
        /// <param name="idExterno">Identificador externo para integrações.</param>
        public Admin(string nome, string email, string idExterno)
        {
            Nome = nome;
            Email = email;
            IdExterno = idExterno;
        }

        #endregion

        #region Métodos de Negócio

        /// <summary>
        /// Adiciona um novo gestor à lista de gestores gerenciados por este administrador.
        /// Antes de adicionar, verifica se já existe um gestor com o mesmo e-mail para evitar duplicidade.
        /// Caso exista, lança uma exceção de conflito de recurso.
        /// </summary>
        /// <param name="nome">Nome completo do gestor.</param>
        /// <param name="email">Endereço de e-mail do gestor.</param>
        /// <param name="idExterno">Identificador externo do gestor.</param>
        /// <param name="setor">Setor de atuação do gestor.</param>
        /// <returns>Retorna a nova entidade <see cref="Gestor"/> criada e adicionada à lista.</returns>
        /// <exception cref="ConflitoDeRecursoException">
        /// Lançada quando já existe um gestor com o mesmo e-mail sob a gerência deste administrador.
        /// </exception>
        public Gestor AdicionarGestor(string nome, string email, string idExterno, string setor)
        {
            // Verifica se já existe um gestor com o mesmo e-mail (case insensitive).
            if (_gestores.Any(g => g.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ConflitoDeRecursoException($"Já existe um gestor com o e-mail {email} sob a gerência deste administrador.");
            }

            // Cria o novo gestor e adiciona à lista interna.
            var novoGestor = new Gestor(nome, email, idExterno, setor, this.Id);
            _gestores.Add(novoGestor);

            return novoGestor;
        }

        #endregion
    }
}