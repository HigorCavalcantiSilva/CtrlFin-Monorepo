using Aplicacao.DTO;
using Aplicacao.DTO.Grupo;

namespace Aplicacao.Interfaces.Servicos
{
    public interface IGrupoServico
    {
        Task<bool> PertenceAoUsuarioAsync(int grupoId);
        Task<ResponseDTO<VisualizarGrupoDTO>> ObterPorId(int grupoId);
        Task<ResponseDTO<List<VisualizarGrupoDTO>>> ObterLista();
        Task<ResponseDTO<VisualizarGrupoDTO>> Inserir(CriarGrupoDTO grupoDTO);
        Task<ResponseDTO<VisualizarGrupoDTO>> Atualizar(AtualizarGrupoDTO grupoDTO);
        Task<ResponseDTO<string>> Deletar(int grupoId);
    }
}
