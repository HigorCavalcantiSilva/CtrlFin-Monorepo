using Dominio.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dominio.Entidades
{
    public class Ganho : IUsuarioPossuido
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public int GrupoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public double Valor { get; set; }
        public bool Recebido { get; set; }
        public int? GanhoRecorrenteId { get; set; }
        public DateTime MesAno { get; set; }
        public EContaMovimentada ContaMovimentada { get; set; }
        public bool Ativo { get; set; } = true;

        [ForeignKey("GrupoId")]
        public Grupo Grupo { get; set; }
    }
}
