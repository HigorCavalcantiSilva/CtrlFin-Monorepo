using Aplicacao.DTO;
using Aplicacao.DTO.Ganho;
using Aplicacao.DTO.GanhoRecorrente;
using Aplicacao.DTO.Gasto;
using Aplicacao.DTO.GastoRecorrente;
using Aplicacao.DTO.ProjecaoFinanceira;
using Aplicacao.Interfaces.Servicos;
using AutoMapper;
using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.AspNetCore.Http;

namespace Aplicacao.Servicos
{
    public class ProjecaoFinanceiraServico(
        IGanhoRepositorio ganhoRepositorio,
        IGanhoRecorrenteRepositorio ganhoRecorrenteRepositorio,
        IGastoRepositorio gastoRepositorio,
        IGastoRecorrenteRepositorio gastoRecorrenteRepositorio,
        IConfiguracaoServico configuracaoServico,
        IGrupoServico grupoServico,
        IMapper mapper) : IProjecaoFinanceiraServico
    {
        private readonly IGanhoRepositorio _ganhoRepositorio = ganhoRepositorio;
        private readonly IGanhoRecorrenteRepositorio _ganhoRecorrenteRepositorio = ganhoRecorrenteRepositorio;
        private readonly IGastoRepositorio _gastoRepositorio = gastoRepositorio;
        private readonly IGastoRecorrenteRepositorio _gastoRecorrenteRepositorio = gastoRecorrenteRepositorio;
        private readonly IConfiguracaoServico _configuracaoServico = configuracaoServico;
        private readonly IGrupoServico _grupoServico = grupoServico;
        private readonly IMapper _mapper = mapper;

        public async Task<ResponseDTO<ProjecaoFinanceiraMesDTO>> ObterFinancasMesAtual()
        {
            DateTime dataAtual = DateTime.Now;
            DateTime inicioMes = InicioDoMes(dataAtual);
            DadosProjecao dados = await CarregarDadosProjecao(inicioMes, inicioMes.AddMonths(1));
            var configuracao = await _configuracaoServico.ObterConfiguracao();
            double poupancaInicial = configuracao.Codigo == StatusCodes.Status200OK
                ? configuracao.Dados!.PoupancaValorAtual
                : 0;

            return new(
                StatusCodes.Status200OK,
                CriarProjecaoMes(dados, inicioMes, poupancaInicial));
        }

        public async Task<ResponseDTO<List<ProjecaoFinanceiraMesDTO>>> ObterFinancasMesesPosterioresProvisionado(
            int quantidadeMesesPosteriores)
        {
            if (quantidadeMesesPosteriores <= 0)
                return new(StatusCodes.Status200OK, new List<ProjecaoFinanceiraMesDTO>());

            DateTime dataAtual = DateTime.Now;
            DateTime inicioMesAtual = InicioDoMes(dataAtual);
            DateTime fimPeriodo = inicioMesAtual.AddMonths(quantidadeMesesPosteriores + 1);
            DadosProjecao dados = await CarregarDadosProjecao(inicioMesAtual, fimPeriodo);
            var configuracao = await _configuracaoServico.ObterConfiguracao();
            double poupancaInicial = configuracao.Codigo == StatusCodes.Status200OK
                ? configuracao.Dados!.PoupancaValorAtual
                : 0;

            ProjecaoFinanceiraMesDTO mesAnterior = CriarProjecaoMes(dados, inicioMesAtual, poupancaInicial);
            List<ProjecaoFinanceiraMesDTO> mesesPosteriores = new(quantidadeMesesPosteriores);

            for (int i = 1; i <= quantidadeMesesPosteriores; i++)
            {
                DateTime mesProjetado = inicioMesAtual.AddMonths(i);
                ProjecaoFinanceiraMesDTO projecao = CriarProjecaoMes(
                    dados,
                    mesProjetado,
                    mesAnterior.TotaisMes!.ValorPoupancaAtual);

                mesesPosteriores.Add(projecao);
                mesAnterior = projecao;
            }

            return new(StatusCodes.Status200OK, mesesPosteriores);
        }

        public async Task<ResponseDTO<List<ProjecaoFinanceiraFGTSMesDTO>>> ObterFGTSMesesPosterioresProvisionado(
            int quantidadeMesesPosteriores)
        {
            var configuracaoResponse = await _configuracaoServico.ObterConfiguracao();
            if (configuracaoResponse.Codigo != StatusCodes.Status200OK)
                return new(configuracaoResponse.Codigo, configuracaoResponse.Mensagem);

            double? salarioMensal = await _ganhoRecorrenteRepositorio.ObterValorSalarioMensal();
            if (salarioMensal is null or 0)
                return new(StatusCodes.Status400BadRequest, "Salário não configurado no banco.");

            return new(StatusCodes.Status200OK, CriarProjecaoFgts(
                configuracaoResponse.Dados!,
                salarioMensal.Value,
                quantidadeMesesPosteriores,
                DateTime.Now));
        }

        public async Task<ResponseDTO<ProjecaoFinanceiraPainelDTO>> ObterPainelPlanejamento(
            int quantidadeMesesPosteriores)
        {
            DateTime dataAtual = DateTime.Now;
            DateTime inicioMesAtual = InicioDoMes(dataAtual);
            int mesesPosteriores = Math.Max(0, quantidadeMesesPosteriores);
            DateTime fimPeriodo = inicioMesAtual.AddMonths(mesesPosteriores + 1);

            DadosProjecao dados = await CarregarDadosProjecao(inicioMesAtual, fimPeriodo);
            var configuracaoResponse = await _configuracaoServico.ObterConfiguracao();
            var gruposResponse = await _grupoServico.ObterLista();
            if (gruposResponse.Codigo != StatusCodes.Status200OK)
                return new(gruposResponse.Codigo, gruposResponse.Mensagem);
            if (gruposResponse.Dados is null)
                return new(StatusCodes.Status500InternalServerError, "A API não retornou os grupos do usuário.");

            ProjecaoFinanceiraPainelDTO painel = new()
            {
                MesAtual = CriarProjecaoMes(
                    dados,
                    inicioMesAtual,
                    configuracaoResponse.Codigo == StatusCodes.Status200OK
                        ? configuracaoResponse.Dados!.PoupancaValorAtual
                        : 0),
                Grupos = gruposResponse.Dados
            };

            ProjecaoFinanceiraMesDTO mesAnterior = painel.MesAtual;
            for (int i = 1; i <= mesesPosteriores; i++)
            {
                DateTime mesProjetado = inicioMesAtual.AddMonths(i);
                ProjecaoFinanceiraMesDTO projecao = CriarProjecaoMes(
                    dados,
                    mesProjetado,
                    mesAnterior.TotaisMes!.ValorPoupancaAtual);

                painel.MesesPosteriores.Add(projecao);
                mesAnterior = projecao;
            }

            if (configuracaoResponse.Codigo != StatusCodes.Status200OK)
            {
                painel.ErroFgts = configuracaoResponse.Mensagem;
                return new(StatusCodes.Status200OK, painel);
            }

            ConfiguracaoDTO configuracao = configuracaoResponse.Dados!;
            painel.SaldoFgtsAtual = configuracao.FgtsValorAtual;

            double? salarioMensal = await _ganhoRecorrenteRepositorio.ObterValorSalarioMensal();
            if (salarioMensal is null or 0)
            {
                painel.ErroFgts = "Salário não configurado no banco.";
                return new(StatusCodes.Status200OK, painel);
            }

            painel.FgtsMesesPosteriores = CriarProjecaoFgts(
                configuracao,
                salarioMensal.Value,
                mesesPosteriores,
                dataAtual);

            return new(StatusCodes.Status200OK, painel);
        }

        private async Task<DadosProjecao> CarregarDadosProjecao(DateTime inicio, DateTime fimExclusivo)
        {
            DateTime fimInclusivo = fimExclusivo.AddTicks(-1);
            List<Ganho> ganhos = await _ganhoRepositorio.ObterPorPeriodoAsync(inicio, fimInclusivo);
            List<GanhoRecorrente> ganhosRecorrentes =
                await _ganhoRecorrenteRepositorio.ObterAtivosPorPeriodoAsync(inicio, fimExclusivo);
            List<Gasto> gastos = await _gastoRepositorio.ObterPorPeriodoAsync(inicio, fimInclusivo);
            List<GastoRecorrente> gastosRecorrentes =
                await _gastoRecorrenteRepositorio.ObterAtivosPorPeriodoAsync(inicio, fimExclusivo);

            return new DadosProjecao(
                AgruparPorMes(_mapper.Map<List<VisualizarGanhoDTO>>(ganhos), ganho => ganho.MesAno),
                _mapper.Map<List<VisualizarGanhoRecorrenteDTO>>(ganhosRecorrentes),
                AgruparPorMes(_mapper.Map<List<VisualizarGastoDTO>>(gastos), gasto => gasto.MesAno),
                _mapper.Map<List<VisualizarGastoRecorrenteDTO>>(gastosRecorrentes));
        }

        private static ProjecaoFinanceiraMesDTO CriarProjecaoMes(
            DadosProjecao dados,
            DateTime mes,
            double poupancaAnterior)
        {
            int ano = mes.Year;
            int numeroMes = mes.Month;
            dados.GanhosPorMes.TryGetValue((ano, numeroMes), out List<VisualizarGanhoDTO>? ganhos);
            dados.GastosPorMes.TryGetValue((ano, numeroMes), out List<VisualizarGastoDTO>? gastos);
            ganhos ??= new();
            gastos ??= new();

            HashSet<int> ganhosRecorrentesRegistrados = ganhos
                .Where(ganho => ganho.GanhoRecorrenteId.HasValue)
                .Select(ganho => ganho.GanhoRecorrenteId!.Value)
                .ToHashSet();
            HashSet<int> gastosRecorrentesRegistrados = gastos
                .Where(gasto => gasto.GastoRecorrenteId.HasValue)
                .Select(gasto => gasto.GastoRecorrenteId!.Value)
                .ToHashSet();

            ProjecaoFinanceiraMesDTO projecao = new()
            {
                Mes = numeroMes,
                Ano = ano,
                Ganhos = ganhos,
                GanhosRecorrentes = dados.GanhosRecorrentes
                    .Where(ganho =>
                        EstaAtivoNoMes(ganho.InicioMesAno, ganho.FimMesAno, numeroMes, ano) &&
                        !ganhosRecorrentesRegistrados.Contains(ganho.Id))
                    .ToList(),
                Gastos = gastos,
                GastosRecorrentes = dados.GastosRecorrentes
                    .Where(gasto =>
                        EstaAtivoNoMes(gasto.InicioMesAno, gasto.FimMesAno, numeroMes, ano) &&
                        !gastosRecorrentesRegistrados.Contains(gasto.Id))
                    .ToList()
            };

            projecao.TotaisMes = ProcessarTotais(projecao, poupancaAnterior);
            return projecao;
        }

        private static List<ProjecaoFinanceiraFGTSMesDTO> CriarProjecaoFgts(
            ConfiguracaoDTO configuracao,
            double salarioMensal,
            int quantidadeMesesPosteriores,
            DateTime dataAtual)
        {
            List<ProjecaoFinanceiraFGTSMesDTO> projecoes = new();
            double valorFgtsSeguinte = configuracao.FgtsValorAtual;

            for (int i = 1; i <= quantidadeMesesPosteriores; i++)
            {
                DateTime mesProjetado = dataAtual.AddMonths(i);
                ProjecaoFinanceiraFGTSMesDTO projecao = new()
                {
                    Mes = mesProjetado.Month,
                    Ano = mesProjetado.Year,
                    ValorFGTS = valorFgtsSeguinte
                };

                valorFgtsSeguinte = projecao.ValorFGTS + Math.Round(
                    (projecao.ValorFGTS * configuracao.FgtsPorcentagemJurosMensal)
                    + (salarioMensal / 100 * configuracao.FgtsPorcentagemSalario),
                    2);

                projecoes.Add(projecao);
            }

            return projecoes;
        }

        private static Dictionary<(int Ano, int Mes), List<T>> AgruparPorMes<T>(
            IEnumerable<T> items,
            Func<T, DateTime> obterData)
        {
            return items
                .GroupBy(item =>
                {
                    DateTime data = obterData(item);
                    return (data.Year, data.Month);
                })
                .ToDictionary(grupo => grupo.Key, grupo => grupo.ToList());
        }

        private static DateTime InicioDoMes(DateTime data) => new(data.Year, data.Month, 1);

        private static bool EstaAtivoNoMes(DateTime? inicio, DateTime? fim, int mes, int ano)
        {
            DateTime primeiroDiaMes = new(ano, mes, 1);
            DateTime ultimoDiaMes = primeiroDiaMes.AddMonths(1).AddDays(-1);
            return (inicio == null || inicio.Value <= ultimoDiaMes) &&
                   (fim == null || fim.Value >= primeiroDiaMes);
        }

        private static ProjecaoFinanceiraTotaisMesDTO ProcessarTotais(
            ProjecaoFinanceiraMesDTO projecaoFinanceiraMesDTO,
            double poupancaAnterior)
        {
            double totalGanho = 0;
            totalGanho += projecaoFinanceiraMesDTO.Ganhos.Sum(ganho => ganho.Valor);
            totalGanho += projecaoFinanceiraMesDTO.GanhosRecorrentes.Sum(ganho => ganho.Valor);

            double totalGasto = 0;
            totalGasto += projecaoFinanceiraMesDTO.Gastos.Sum(gasto => gasto.Valor);
            totalGasto += projecaoFinanceiraMesDTO.GastosRecorrentes.Sum(gasto => gasto.Valor);

            return new ProjecaoFinanceiraTotaisMesDTO
            {
                ValorTotalGanho = totalGanho,
                ValorTotalGasto = totalGasto,
                ValorPoupancaAnterior = poupancaAnterior,
                ValorPoupancaAtual = totalGanho - totalGasto + poupancaAnterior
            };
        }

        private sealed record DadosProjecao(
            Dictionary<(int Ano, int Mes), List<VisualizarGanhoDTO>> GanhosPorMes,
            List<VisualizarGanhoRecorrenteDTO> GanhosRecorrentes,
            Dictionary<(int Ano, int Mes), List<VisualizarGastoDTO>> GastosPorMes,
            List<VisualizarGastoRecorrenteDTO> GastosRecorrentes);
    }
}
