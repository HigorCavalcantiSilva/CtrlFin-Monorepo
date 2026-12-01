using Dominio.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dominio.Entidades
{
    public class GanhoRecorrente : IUsuarioPossuido
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public int GrupoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public double Valor { get; set; }
        public DateTime? InicioMesAno { get; set; }
        public DateTime? FimMesAno { get; set; }
        public EContaMovimentada ContaMovimentada { get; set; }
        public bool Ativo { get; set; } = true;

        [ForeignKey("GrupoId")]
        public Grupo Grupo { get; set; }
    }
}
