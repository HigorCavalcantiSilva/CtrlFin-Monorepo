using Aplicacao.DTO;
using Aplicacao.DTO.Ganho;

namespace Aplicacao.Interfaces.Servicos
{
    public interface IGanhoServico
    {
        Task<ResponseDTO<VisualizarGanhoDTO>> ObterPorId(int gastoId);
        Task<ResponseDTO<List<VisualizarGanhoDTO>>> ObterLista();
        Task<ResponseDTO<List<VisualizarGanhoDTO>>> ObterListaPorMesAno(int mes, int ano);
        Task<ResponseDTO<VisualizarGanhoDTO>> Inserir(CriarGanhoDTO ganhoDTO);
        Task<ResponseDTO<VisualizarGanhoDTO>> Atualizar(AtualizarGanhoDTO ganhoDTO);
        Task<ResponseDTO<string>> Deletar(int ganhoId);
    }
}
