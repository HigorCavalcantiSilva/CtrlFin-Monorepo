using Dominio.Enums;

namespace Aplicacao.DTO.Gasto
{
    public class GastoDTO
    {
        public int GrupoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public double Valor { get; set; }
        public bool Recebido { get; set; }
        public DateTime MesAno { get; set; }
        public EContaMovimentada ContaMovimentada { get; set; }
        public int QuantidadeParcelas { get; set; } = 0;
    }
}
