using Dominio.Enums;

namespace Aplicacao.DTO.GanhoRecorrente
{
    public class GanhoRecorrenteDTO
    {
        public int GrupoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public double Valor { get; set; }
        public DateTime? InicioMesAno { get; set; }
        public DateTime? FimMesAno { get; set; }
        public EContaMovimentada ContaMovimentada { get; set; }
    }
}
