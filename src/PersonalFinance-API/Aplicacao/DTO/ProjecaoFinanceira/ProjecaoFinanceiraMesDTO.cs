using Aplicacao.DTO.Ganho;
using Aplicacao.DTO.GanhoRecorrente;
using Aplicacao.DTO.Gasto;
using Aplicacao.DTO.GastoRecorrente;

namespace Aplicacao.DTO.ProjecaoFinanceira
{
    public class ProjecaoFinanceiraMesDTO
    {
        public int Mes { get; set; }
        public int Ano { get; set; }
        public List<VisualizarGanhoDTO> Ganhos { get; set; }
        public List<VisualizarGanhoRecorrenteDTO> GanhosRecorrentes { get; set; }
        public List<VisualizarGastoDTO> Gastos { get; set; }
        public List<VisualizarGastoRecorrenteDTO> GastosRecorrentes { get; set; }
        public ProjecaoFinanceiraTotaisMesDTO? TotaisMes { get; set; }

        public ProjecaoFinanceiraMesDTO()
        {
            Ganhos = new();
            GanhosRecorrentes = new();
            Gastos = new();
            GastosRecorrentes = new();
        }
    }
}
