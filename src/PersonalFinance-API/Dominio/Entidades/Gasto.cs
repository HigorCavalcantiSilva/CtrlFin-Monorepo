using Dominio.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dominio.Entidades
{
    public class Gasto : IUsuarioPossuido
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public int GrupoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public double Valor { get; set; }
        public bool Pago { get; set; }
        public int? GastoRecorrenteId { get; set; }
        public DateTime MesAno { get; set; }
        public EContaMovimentada ContaMovimentada { get; set; }
        public int? GastoParcelaInicialId { get; set; }
        public int? TotalParcelas { get; set; }
        public int? AtualParcela { get; set; }
        public bool Ativo { get; set; } = true;

        [ForeignKey(nameof(GastoParcelaInicialId))]
        public Gasto? GastoParcelaInicial { get; set; }

        [ForeignKey("GrupoId")]
        public Grupo Grupo { get; set; }
    }
}
