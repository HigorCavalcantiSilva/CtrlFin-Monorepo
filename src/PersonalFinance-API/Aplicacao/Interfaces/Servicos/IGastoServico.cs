using Aplicacao.DTO;
using Aplicacao.DTO.Gasto;

namespace Aplicacao.Interfaces.Servicos
{
    public interface IGastoServico
    {
        Task<ResponseDTO<VisualizarGastoDTO>> ObterPorId(int gastoId);
        Task<ResponseDTO<List<VisualizarGastoDTO>>> ObterLista();
        Task<ResponseDTO<List<VisualizarGastoDTO>>> ObterListaPorMesAno(int mes, int ano);
        Task<ResponseDTO<VisualizarGastoDTO>> Inserir(CriarGastoDTO ganhoDTO);
        Task<ResponseDTO<VisualizarGastoDTO>> Atualizar(AtualizarGastoDTO ganhoDTO);
        Task<ResponseDTO<string>> Deletar(int ganhoId);
    }
}
