using Aplicacao.DTO;
using Aplicacao.DTO.ProjecaoFinanceira;

namespace Aplicacao.Interfaces.Servicos
{
    public interface IProjecaoFinanceiraServico
    {
        Task<ResponseDTO<ProjecaoFinanceiraMesDTO>> ObterFinancasMesAtual();
        Task<ResponseDTO<List<ProjecaoFinanceiraMesDTO>>> ObterFinancasMesesPosterioresProvisionado(int quantidadeMesesPosteriores);
        Task<ResponseDTO<List<ProjecaoFinanceiraFGTSMesDTO>>> ObterFGTSMesesPosterioresProvisionado(int quantidadeMesesPosteriores);
        Task<ResponseDTO<ProjecaoFinanceiraPainelDTO>> ObterPainelPlanejamento(int quantidadeMesesPosteriores);
    }
}
