using Loop.Dominio.DTOs;

namespace Loop.Dominio.Interfaces;

public interface IAutenticacaoExternaServico
{
    Task<UsuarioExternoDto> BuscarUsuarioExternoPorEmailAsync(string email);
}