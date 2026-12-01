using Dominio.Enums;

namespace Aplicacao.DTO.Ganho
{
    public class GanhoDTO
    {
        public int GrupoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public double Valor { get; set; }
        public bool Recebido { get; set; }
        public DateTime MesAno { get; set; }
        public EContaMovimentada ContaMovimentada { get; set; }
    }
}
