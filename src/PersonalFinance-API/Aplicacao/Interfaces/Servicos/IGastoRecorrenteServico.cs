using Aplicacao.DTO;
using Aplicacao.DTO.Gasto;
using Aplicacao.DTO.GastoRecorrente;

namespace Aplicacao.Interfaces.Servicos
{
    public interface IGastoRecorrenteServico
    {
        Task<ResponseDTO<VisualizarGastoRecorrenteDTO>> ObterPorId(int gastoRecorrenteId);
        Task<ResponseDTO<List<VisualizarGastoRecorrenteDTO>>> ObterLista();
        Task<ResponseDTO<VisualizarGastoRecorrenteDTO>> Inserir(CriarGastoRecorrenteDTO gastoRecorrenteDTO);
        Task<ResponseDTO<VisualizarGastoRecorrenteDTO>> Atualizar(AtualizarGastoRecorrenteDTO gastoRecorrenteDTO);
        Task<ResponseDTO<VisualizarGastoDTO>> RegistrarOcorrencia(int gastoRecorrenteId, int mes, int ano, bool pago);
        Task<ResponseDTO<VisualizarGastoDTO>> AtualizarValorOcorrencia(int gastoRecorrenteId, int mes, int ano, double valor);
        Task<ResponseDTO<string>> Deletar(int gastoRecorrenteId);
    }
}
