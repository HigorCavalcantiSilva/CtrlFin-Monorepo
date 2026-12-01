using Aplicacao.Interfaces.Servicos;
using AutoMapper;
using Dominio.Entidades;

namespace Aplicacao.Servicos
{
    public class ParcelamentoServico(IMapper mapper) : IParcelamentoServico
    {
        private readonly IMapper _mapper = mapper;

        public List<Gasto> ParcelarGasto(Gasto entidadeOrigem, int quantidadeParcelas, double valorPorParcela)
        {
            if (quantidadeParcelas <= 1)
                return [];

            entidadeOrigem.TotalParcelas = quantidadeParcelas;
            entidadeOrigem.AtualParcela = 1;

            List<Gasto> parcelas = new();

            for(int i = 2; i <= quantidadeParcelas; i++)
            {
                Gasto parcelamentoAtual = _mapper.Map<Gasto>(entidadeOrigem);
                
                parcelamentoAtual.Id = 0;
                parcelamentoAtual.GastoParcelaInicial = entidadeOrigem;
                parcelamentoAtual.AtualParcela = i;
                parcelamentoAtual.MesAno = entidadeOrigem.MesAno.AddMonths(i - 1);
                parcelamentoAtual.Valor = valorPorParcela;

                parcelas.Add(parcelamentoAtual);
            }

            return parcelas;
        }

        public Gasto? DesfazerParcelasGasto(Gasto entidadeOrigem)
        {
            entidadeOrigem.TotalParcelas = null;
            entidadeOrigem.AtualParcela = null;

            return entidadeOrigem;
        }
    }
}
