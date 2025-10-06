using System.Threading.Tasks;
using Loop.Dominio.DTOs;       
using Loop.Dominio.Interfaces;  

namespace Loop.Infra.ServicosExternos.Servicos
{
    // A classe deve implementar a interface que definimos
    public class SectiAutenticacaoServico : IAutenticacaoExternaServico
    {
        // CONSTRUTOR CORRIGIDO: Sem tipo de retorno (sem 'void')
        public SectiAutenticacaoServico() { }

        public Task<UsuarioExternoDto?> BuscarUsuarioExternoPorEmailAsync(string email) // TIPO DE RETORNO AJUSTADO para aceitar nulo
        {
            if (email.EndsWith("@email.com"))
            {
                var fakeUser = new UsuarioExternoDto
                {
                    Id = System.Guid.NewGuid().ToString(),
                    Nome = "Usuário Fake de Teste",
                    Email = email
                };
                
                return Task.FromResult<UsuarioExternoDto?>(fakeUser);
            }

            
            return Task.FromResult<UsuarioExternoDto?>(null);
        }
    }
}