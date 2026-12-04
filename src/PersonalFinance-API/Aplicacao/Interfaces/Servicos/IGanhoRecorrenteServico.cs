using Aplicacao.DTO;
using Aplicacao.DTO.Ganho;
using Aplicacao.DTO.GanhoRecorrente;

namespace Aplicacao.Interfaces.Servicos
{
    public interface IGanhoRecorrenteServico
    {
        Task<ResponseDTO<VisualizarGanhoRecorrenteDTO>> ObterPorId(int ganhoRecorrenteId);
        Task<ResponseDTO<List<VisualizarGanhoRecorrenteDTO>>> ObterLista();
        Task<ResponseDTO<VisualizarGanhoRecorrenteDTO>> Inserir(CriarGanhoRecorrenteDTO ganhoRecorrenteDTO);
        Task<ResponseDTO<VisualizarGanhoRecorrenteDTO>> Atualizar(AtualizarGanhoRecorrenteDTO ganhoRecorrenteDTO);
        Task<ResponseDTO<VisualizarGanhoDTO>> RegistrarOcorrencia(int ganhoRecorrenteId, int mes, int ano, bool recebido);
        Task<ResponseDTO<VisualizarGanhoDTO>> AtualizarValorOcorrencia(int ganhoRecorrenteId, int mes, int ano, double valor);
        Task<ResponseDTO<string>> Deletar(int ganhoRecorrenteId);
        Task<double?> ObterSalarioMensal();
    }
}
