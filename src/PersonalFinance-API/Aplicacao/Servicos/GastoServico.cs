using Aplicacao.DTO;
using Aplicacao.DTO.Ganho;
using Aplicacao.DTO.Gasto;
using Aplicacao.Interfaces.Servicos;
using AutoMapper;
using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.AspNetCore.Http;

namespace Aplicacao.Servicos
{
    public class GastoServico(
        IGastoRepositorio repositorio,
        IMapper mapper,
        IParcelamentoServico parcelamentoServico,
        IGrupoServico grupoServico) : IGastoServico
    {
        private readonly IGastoRepositorio _repositorio = repositorio;
        private readonly IMapper _mapper = mapper;
        private readonly IParcelamentoServico _parcelamentoServico = parcelamentoServico;
        private readonly IGrupoServico _grupoServico = grupoServico;

        public async Task<ResponseDTO<VisualizarGastoDTO>> Atualizar(AtualizarGastoDTO gastoDTO)
        {
            if (!gastoDTO.Id.HasValue)
                return new(StatusCodes.Status400BadRequest, "ID do registro não informado");

            Gasto? gastoEncontrado = await _repositorio.ObterPorIdAsync((int)gastoDTO.Id);
            if (gastoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Gasto não encontrado!");

            if (!await _grupoServico.PertenceAoUsuarioAsync(gastoDTO.GrupoId))
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            _mapper.Map(gastoDTO, gastoEncontrado);

            _repositorio.Atualizar(gastoEncontrado);

            if (gastoDTO.QuantidadeParcelas > 1 && gastoEncontrado.GastoParcelaInicialId is null)
            {
                _parcelamentoServico.DesfazerParcelasGasto(gastoEncontrado);
                List<Gasto> parcelas = await _repositorio.ObterTodasParcelasPorParcelaInicialId(gastoEncontrado.Id);
                _repositorio.RemoverVarios(parcelas);

                List<Gasto> gastosParcelados = PrepararParcelas(gastoEncontrado, gastoDTO);

                if (gastosParcelados.Count == 0)
                    return new(StatusCodes.Status400BadRequest, "Os parcelamentos não foram processados. Tente novamente!");

                await _repositorio.InserirVariosAsync(gastosParcelados);
            }

            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoDTO>(gastoEncontrado));
        }

        public async Task<ResponseDTO<string>> Deletar(int gastoId)
        {
            Gasto? gastoEncontrado = await _repositorio.ObterPorIdAsync(gastoId);
            if (gastoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Gasto não encontrado!");

            _repositorio.Remover(gastoEncontrado);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, "Gasto deletado com sucesso!");
        }

        public async Task<ResponseDTO<VisualizarGastoDTO>> Inserir(CriarGastoDTO gastoDTO)
        {
            if (!await _grupoServico.PertenceAoUsuarioAsync(gastoDTO.GrupoId))
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            Gasto gastoNovo = new();
            _mapper.Map(gastoDTO, gastoNovo);

            await _repositorio.InserirAsync(gastoNovo);

            if (gastoDTO.QuantidadeParcelas > 1)
            {
                List<Gasto> gastosParcelados = PrepararParcelas(gastoNovo, gastoDTO);

                if (gastosParcelados.Count == 0)
                    return new(StatusCodes.Status400BadRequest, "Os parcelamentos não foram processados. Tente novamente!");

                await _repositorio.InserirVariosAsync(gastosParcelados);
            }

            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoDTO>(gastoNovo));
        }

        public async Task<ResponseDTO<List<VisualizarGastoDTO>>> ObterLista()
        {
            DateTime primeiroDiaMesAtual = new(DateTime.Today.Year, DateTime.Today.Month, 1);
            List<Gasto> gastosLista = await _repositorio.ObterAtivosDesdeAsync(primeiroDiaMesAtual);

            return new(StatusCodes.Status200OK, _mapper.Map<List<VisualizarGastoDTO>>(gastosLista));
        }

        public async Task<ResponseDTO<List<VisualizarGastoDTO>>> ObterListaPorMesAno(int mes, int ano)
        {
            if (mes is < 1 or > 12 || ano is < 1 or > 9999)
                return new(StatusCodes.Status200OK, new List<VisualizarGastoDTO>());

            DateTime inicio = new(ano, mes, 1);
            DateTime fimInclusivo = ano == 9999 && mes == 12
                ? DateTime.MaxValue
                : inicio.AddMonths(1).AddTicks(-1);
            List<Gasto> gastosLista = await _repositorio.ObterPorPeriodoAsync(inicio, fimInclusivo);

            return new(StatusCodes.Status200OK, _mapper.Map<List<VisualizarGastoDTO>>(gastosLista));
        }

        public async Task<ResponseDTO<VisualizarGastoDTO>> ObterPorId(int gastoId)
        {
            Gasto? gastoEncontrado = await _repositorio.ObterPorIdAsync(gastoId);
            if (gastoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Gasto não encontrado!");

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoDTO>(gastoEncontrado));
        }

        private List<Gasto> PrepararParcelas(Gasto gasto, GastoDTO gastoDTO)
        {
            double valorPorParcela = gasto.Valor;
            List<Gasto> gastosParcelados = _parcelamentoServico.ParcelarGasto(gasto, gastoDTO.QuantidadeParcelas, valorPorParcela);

            return gastosParcelados;
        }
    }
}
