using Aplicacao.DTO.Grupo;

namespace Aplicacao.DTO.ProjecaoFinanceira
{
    public class ProjecaoFinanceiraPainelDTO
    {
        public ProjecaoFinanceiraMesDTO MesAtual { get; set; } = new();
        public List<ProjecaoFinanceiraMesDTO> MesesPosteriores { get; set; } = new();
        public List<ProjecaoFinanceiraFGTSMesDTO> FgtsMesesPosteriores { get; set; } = new();
        public double? SaldoFgtsAtual { get; set; }
        public string? ErroFgts { get; set; }
        public List<VisualizarGrupoDTO> Grupos { get; set; } = new();
    }
}
