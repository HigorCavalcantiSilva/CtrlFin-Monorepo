using Aplicacao.DTO;
using Aplicacao.DTO.Autenticacao;

namespace Aplicacao.Interfaces.Servicos
{
    public interface IAutenticacaoServico
    {
        Task<ResponseDTO<UsuarioAutenticadoDTO>> Cadastrar(CriarUsuarioDTO usuarioDTO);
        Task<ResponseDTO<UsuarioAutenticadoDTO>> Entrar(EntrarDTO usuarioDTO);
        Task<ResponseDTO<UsuarioAutenticadoDTO>> ObterPorId(int usuarioId);
    }
}
