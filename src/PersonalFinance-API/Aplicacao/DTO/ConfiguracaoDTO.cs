namespace Aplicacao.DTO
{
    public class ConfiguracaoDTO
    {
        public int Id { get; set; }
        public double PoupancaValorAtual { get; set; }
        public double FgtsValorAtual { get; set; }
        public double FgtsPorcentagemJurosMensal { get; set; }
        public double FgtsPorcentagemSalario { get; set; }
        public DateTime DataUltimaAtualizacaoValores { get; set; }
    }
}
