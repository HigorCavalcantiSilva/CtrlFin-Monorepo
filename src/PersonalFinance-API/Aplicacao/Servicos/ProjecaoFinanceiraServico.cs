using Aplicacao.DTO;
using Aplicacao.DTO.Ganho;
using Aplicacao.DTO.GanhoRecorrente;
using Aplicacao.DTO.Gasto;
using Aplicacao.DTO.GastoRecorrente;
using Aplicacao.DTO.ProjecaoFinanceira;
using Aplicacao.Interfaces.Servicos;
using Microsoft.AspNetCore.Http;

namespace Aplicacao.Servicos
{
    public class ProjecaoFinanceiraServico(
        IGanhoServico ganhoServico,
        IGanhoRecorrenteServico ganhoRecorrenteServico,
        IGastoServico gastoServico,
        IGastoRecorrenteServico gastoRecorrenteServico,
        IConfiguracaoServico configuracaoServico) : IProjecaoFinanceiraServico
    {
        private readonly IGanhoServico _ganhoServico = ganhoServico;
        private readonly IGanhoRecorrenteServico _ganhoRecorrenteServico = ganhoRecorrenteServico;
        private readonly IGastoServico _gastoServico = gastoServico;
        private readonly IGastoRecorrenteServico _gastoRecorrenteServico = gastoRecorrenteServico;
        private readonly IConfiguracaoServico _configuracaoServico = configuracaoServico;

        public async Task<ResponseDTO<List<ProjecaoFinanceiraFGTSMesDTO>>> ObterFGTSMesesPosterioresProvisionado(int quantidadeMesesPosteriores)
        {
            List<ProjecaoFinanceiraFGTSMesDTO> projecaoFinanceiraFGTSMesDTOs = new();
            DateTime dataAtual = DateTime.Now;

            var configuracaoResponse = await _configuracaoServico.ObterConfiguracao();
            if (configuracaoResponse.Codigo != StatusCodes.Status200OK)
                return new(configuracaoResponse.Codigo, configuracaoResponse.Mensagem);

            ConfiguracaoDTO configuracaoDTO = configuracaoResponse.Dados!;
            double valorFgts = configuracaoDTO.FgtsValorAtual;
            double valorFgtsSeguinte = valorFgts;

            double? salarioMensal = await _ganhoRecorrenteServico.ObterSalarioMensal();
            if (salarioMensal is null or 0)
                return new(StatusCodes.Status400BadRequest, "Salário não configurado no banco.");

            for (int i = 0; i < quantidadeMesesPosteriores; i++)
            {
                dataAtual = dataAtual.AddMonths(1);

                ProjecaoFinanceiraFGTSMesDTO projecaoFinanceiraFGTSMesDTO = new()
                {
                    Mes = dataAtual.Month,
                    Ano = dataAtual.Year,
                    ValorFGTS = valorFgtsSeguinte
                };

                valorFgtsSeguinte = projecaoFinanceiraFGTSMesDTO.ValorFGTS + Math.Round((projecaoFinanceiraFGTSMesDTO.ValorFGTS * configuracaoDTO.FgtsPorcentagemJurosMensal)
                    + (salarioMensal!.Value / 100 * configuracaoDTO.FgtsPorcentagemSalario), 2);

                projecaoFinanceiraFGTSMesDTOs.Add(projecaoFinanceiraFGTSMesDTO);
            }

            return new(StatusCodes.Status200OK, projecaoFinanceiraFGTSMesDTOs);
        }

        public async Task<ResponseDTO<ProjecaoFinanceiraMesDTO>> ObterFinancasMesAtual()
        {
            DateTime dataAtual = DateTime.Now;
            int mes = dataAtual.Month;
            int ano = dataAtual.Year;

            ProjecaoFinanceiraMesDTO projecaoFinanceiraMesDTO = await ObterFinancasPorMes(mes, ano);

            return new(StatusCodes.Status200OK, projecaoFinanceiraMesDTO);
        }

        public async Task<ResponseDTO<List<ProjecaoFinanceiraMesDTO>>> ObterFinancasMesesPosterioresProvisionado(int quantidadeMesesPosteriores)
        {
            List<ProjecaoFinanceiraMesDTO> projecaoFinanceiraMesDTOs = new();
            DateTime dataAtual = DateTime.Now;
            ProjecaoFinanceiraMesDTO? projecaoFinanceiraMesAnteriorDTO = quantidadeMesesPosteriores > 0
                ? await ObterFinancasPorMes(dataAtual.Month, dataAtual.Year)
                : null;

            for (int i = 0; i < quantidadeMesesPosteriores; i++)
            {
                dataAtual = dataAtual.AddMonths(1);
                ProjecaoFinanceiraMesDTO projecaoFinanceiraMesDTO =
                    await ObterFinancasPorMes(
                        dataAtual.Month,
                        dataAtual.Year,
                        projecaoFinanceiraMesAnteriorDTO?.TotaisMes?.ValorPoupancaAtual);

                projecaoFinanceiraMesDTOs.Add(projecaoFinanceiraMesDTO);
                projecaoFinanceiraMesAnteriorDTO = projecaoFinanceiraMesDTO;
            }

            return new(StatusCodes.Status200OK, projecaoFinanceiraMesDTOs);
        }

        private async Task<ProjecaoFinanceiraMesDTO> ObterFinancasPorMes(int mes, int ano, double? poupancaAnterior = null)
        {
            ProjecaoFinanceiraMesDTO projecaoFinanceiraMesDTO = new()
            {
                Mes = mes,
                Ano = ano
            };

            ResponseDTO<List<VisualizarGanhoDTO>> responseGanhos = await _ganhoServico.ObterListaPorMesAno(mes, ano);
            if (responseGanhos.Codigo == StatusCodes.Status200OK)
                projecaoFinanceiraMesDTO.Ganhos = responseGanhos.Dados!;

            ResponseDTO<List<VisualizarGanhoRecorrenteDTO>> responseGanhosRecorrentes = await _ganhoRecorrenteServico.ObterLista();
            if (responseGanhosRecorrentes.Codigo == StatusCodes.Status200OK)
                projecaoFinanceiraMesDTO.GanhosRecorrentes = responseGanhosRecorrentes.Dados!
                    .Where(ganho =>
                        EstaAtivoNoMes(ganho.InicioMesAno, ganho.FimMesAno, mes, ano) &&
                        !projecaoFinanceiraMesDTO.Ganhos.Any(item => item.GanhoRecorrenteId == ganho.Id))
                    .ToList();

            ResponseDTO<List<VisualizarGastoDTO>> responseGastos = await _gastoServico.ObterListaPorMesAno(mes, ano);
            if (responseGastos.Codigo == StatusCodes.Status200OK)
                projecaoFinanceiraMesDTO.Gastos = responseGastos.Dados!;

            ResponseDTO<List<VisualizarGastoRecorrenteDTO>> responseGastosRecorrentes = await _gastoRecorrenteServico.ObterLista();
            if (responseGastos.Codigo == StatusCodes.Status200OK)
                projecaoFinanceiraMesDTO.GastosRecorrentes = responseGastosRecorrentes.Dados!
                    .Where(gasto =>
                        EstaAtivoNoMes(gasto.InicioMesAno, gasto.FimMesAno, mes, ano) &&
                        !projecaoFinanceiraMesDTO.Gastos.Any(item => item.GastoRecorrenteId == gasto.Id))
                    .ToList();

            double? valorPoupanca = poupancaAnterior;
            if (poupancaAnterior is null)
            {
                var configuracaoResponse = await _configuracaoServico.ObterConfiguracao();
                if (configuracaoResponse.Codigo != StatusCodes.Status200OK)
                    valorPoupanca = 0;
                else
                    valorPoupanca = configuracaoResponse.Dados!.PoupancaValorAtual;
            }

            projecaoFinanceiraMesDTO.TotaisMes = ProcessarTotais(projecaoFinanceiraMesDTO, valorPoupanca!.Value);

            return projecaoFinanceiraMesDTO;
        }

        private static bool EstaAtivoNoMes(DateTime? inicio, DateTime? fim, int mes, int ano)
        {
            DateTime primeiroDiaMes = new(ano, mes, 1);
            DateTime ultimoDiaMes = primeiroDiaMes.AddMonths(1).AddDays(-1);
            return (inicio == null || inicio.Value <= ultimoDiaMes) &&
                   (fim == null || fim.Value >= primeiroDiaMes);
        }

        private static ProjecaoFinanceiraTotaisMesDTO ProcessarTotais(ProjecaoFinanceiraMesDTO projecaoFinanceiraMesDTO, double poupancaAnterior)
        {
            ProjecaoFinanceiraTotaisMesDTO projecaoFinanceiraTotaisMesDTO = new();

            double totalGanho = 0;
            totalGanho += projecaoFinanceiraMesDTO.Ganhos.Sum(ganho => ganho.Valor);
            totalGanho += projecaoFinanceiraMesDTO.GanhosRecorrentes.Sum(ganhoRecorrente => ganhoRecorrente.Valor);
            projecaoFinanceiraTotaisMesDTO.ValorTotalGanho = totalGanho;

            double totalGasto = 0;
            totalGasto += projecaoFinanceiraMesDTO.Gastos.Sum(gasto => gasto.Valor);
            totalGasto += projecaoFinanceiraMesDTO.GastosRecorrentes.Sum(gastoRecorrente => gastoRecorrente.Valor);
            projecaoFinanceiraTotaisMesDTO.ValorTotalGasto = totalGasto;

            projecaoFinanceiraTotaisMesDTO.ValorPoupancaAnterior = poupancaAnterior;
            projecaoFinanceiraTotaisMesDTO.ValorPoupancaAtual = totalGanho - totalGasto + poupancaAnterior;

            return projecaoFinanceiraTotaisMesDTO;
        }
    }
}
