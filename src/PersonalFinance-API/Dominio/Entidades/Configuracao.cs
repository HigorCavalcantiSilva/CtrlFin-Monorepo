namespace Dominio.Entidades
{
    public class Configuracao : IUsuarioPossuido
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public double PoupancaValorAtual { get; set; }
        public double FgtsValorAtual { get; set; }
        public double FgtsPorcentagemJurosMensal { get; set; }
        public double FgtsPorcentagemSalario { get; set; }
        public DateTime DataUltimaAtualizacaoValores { get; set; }
    }
}
