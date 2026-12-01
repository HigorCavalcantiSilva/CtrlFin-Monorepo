using Dominio.Entidades;

namespace Aplicacao.Interfaces.Servicos
{
    public interface IParcelamentoServico
    {
        public List<Gasto> ParcelarGasto(Gasto entidadeOrigem, int quantidadeParcelas, double valorPorParcela);
        public Gasto? DesfazerParcelasGasto(Gasto entidadeOrigem);
    }
}
