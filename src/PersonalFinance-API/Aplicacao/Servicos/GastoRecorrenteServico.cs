using Aplicacao.DTO;
using Aplicacao.DTO.Gasto;
using Aplicacao.DTO.GastoRecorrente;
using Aplicacao.Interfaces.Servicos;
using AutoMapper;
using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.AspNetCore.Http;

namespace Aplicacao.Servicos
{
    public class GastoRecorrenteServico(
        IGastoRecorrenteRepositorio repositorio,
        IGastoRepositorio gastoRepositorio,
        IMapper mapper,
        IGrupoServico grupoServico) : IGastoRecorrenteServico
    {
        private readonly IGastoRecorrenteRepositorio _repositorio = repositorio;
        private readonly IGastoRepositorio _gastoRepositorio = gastoRepositorio;
        private readonly IMapper _mapper = mapper;
        private readonly IGrupoServico _grupoServico = grupoServico;

        public async Task<ResponseDTO<VisualizarGastoRecorrenteDTO>> Atualizar(AtualizarGastoRecorrenteDTO ganhoRecorrenteDTO)
        {
            if (!ganhoRecorrenteDTO.Id.HasValue)
                return new(StatusCodes.Status400BadRequest, "ID do registro não informado");

            GastoRecorrente? ganhoEncontrado = await _repositorio.ObterPorIdAsync((int)ganhoRecorrenteDTO.Id);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Gasto Recorrente não encontrado!");

            if (!await _grupoServico.PertenceAoUsuarioAsync(ganhoRecorrenteDTO.GrupoId))
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            _mapper.Map(ganhoRecorrenteDTO, ganhoEncontrado);

            _repositorio.Atualizar(ganhoEncontrado);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoRecorrenteDTO>(ganhoEncontrado));
        }

        public async Task<ResponseDTO<string>> Deletar(int ganhoId)
        {
            GastoRecorrente? ganhoEncontrado = await _repositorio.ObterPorIdAsync(ganhoId);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Gasto Recorrente não encontrado!");

            _repositorio.Remover(ganhoEncontrado);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, "Gasto Recorrente deletado com sucesso!");
        }

        public async Task<ResponseDTO<VisualizarGastoRecorrenteDTO>> Inserir(CriarGastoRecorrenteDTO ganhoRecorrenteDTO)
        {
            if (!await _grupoServico.PertenceAoUsuarioAsync(ganhoRecorrenteDTO.GrupoId))
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            GastoRecorrente ganhoNovo = new();
            _mapper.Map(ganhoRecorrenteDTO, ganhoNovo);

            await _repositorio.InserirAsync(ganhoNovo);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoRecorrenteDTO>(ganhoNovo));
        }

        public async Task<ResponseDTO<VisualizarGastoDTO>> RegistrarOcorrencia(int gastoRecorrenteId, int mes, int ano, bool pago)
        {
            if (mes is < 1 or > 12 || ano is < 1 or > 9999)
                return new(StatusCodes.Status400BadRequest, "Mês ou ano inválido.");

            GastoRecorrente? recorrencia = await _repositorio.ObterPorIdAsync(gastoRecorrenteId);
            if (recorrencia is null)
                return new(StatusCodes.Status404NotFound, "Gasto recorrente não encontrado.");

            DateTime mesOcorrencia = new(ano, mes, 1);
            DateTime fimMesOcorrencia = ano == 9999 && mes == 12
                ? DateTime.MaxValue
                : mesOcorrencia.AddMonths(1).AddTicks(-1);
            DateTime ultimoDiaMes = ano == 9999 && mes == 12
                ? DateTime.MaxValue
                : mesOcorrencia.AddMonths(1).AddDays(-1);
            if (!recorrencia.Ativo ||
                (recorrencia.InicioMesAno.HasValue && recorrencia.InicioMesAno.Value > ultimoDiaMes) ||
                (recorrencia.FimMesAno.HasValue && recorrencia.FimMesAno.Value < mesOcorrencia))
            {
                return new(StatusCodes.Status400BadRequest, "A recorrência não está ativa no mês informado.");
            }

            Gasto? ocorrenciaExistente = await _gastoRepositorio.ObterOcorrenciaRecorrenteAsync(
                gastoRecorrenteId,
                mesOcorrencia,
                fimMesOcorrencia);
            if (ocorrenciaExistente is not null)
            {
                ocorrenciaExistente.Pago = pago;
                _gastoRepositorio.Atualizar(ocorrenciaExistente);
                await _gastoRepositorio.SaveChangesAsync();
                return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoDTO>(ocorrenciaExistente));
            }

            Gasto gasto = new()
            {
                GrupoId = recorrencia.GrupoId,
                Descricao = recorrencia.Descricao,
                Valor = recorrencia.Valor,
                Pago = pago,
                GastoRecorrenteId = recorrencia.Id,
                MesAno = mesOcorrencia,
                ContaMovimentada = recorrencia.ContaMovimentada,
            };

            await _gastoRepositorio.InserirAsync(gasto);
            await _gastoRepositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoDTO>(gasto));
        }

        public async Task<ResponseDTO<VisualizarGastoDTO>> AtualizarValorOcorrencia(
            int gastoRecorrenteId,
            int mes,
            int ano,
            double valor)
        {
            if (mes is < 1 or > 12 || ano is < 1 or > 9999)
                return new(StatusCodes.Status400BadRequest, "Mês ou ano inválido.");
            if (!double.IsFinite(valor) || valor <= 0)
                return new(StatusCodes.Status400BadRequest, "O valor deve ser maior que zero.");

            GastoRecorrente? recorrencia = await _repositorio.ObterPorIdAsync(gastoRecorrenteId);
            if (recorrencia is null)
                return new(StatusCodes.Status404NotFound, "Gasto recorrente não encontrado.");

            DateTime mesOcorrencia = new(ano, mes, 1);
            DateTime fimMesOcorrencia = ano == 9999 && mes == 12
                ? DateTime.MaxValue
                : mesOcorrencia.AddMonths(1).AddTicks(-1);
            DateTime ultimoDiaMes = ano == 9999 && mes == 12
                ? DateTime.MaxValue
                : mesOcorrencia.AddMonths(1).AddDays(-1);
            if (!recorrencia.Ativo ||
                (recorrencia.InicioMesAno.HasValue && recorrencia.InicioMesAno.Value > ultimoDiaMes) ||
                (recorrencia.FimMesAno.HasValue && recorrencia.FimMesAno.Value < mesOcorrencia))
            {
                return new(StatusCodes.Status400BadRequest, "A recorrência não está ativa no mês informado.");
            }

            Gasto? ocorrencia = await _gastoRepositorio.ObterOcorrenciaRecorrenteAsync(
                gastoRecorrenteId,
                mesOcorrencia,
                fimMesOcorrencia);
            if (ocorrencia is not null)
            {
                ocorrencia.Valor = valor;
                await _gastoRepositorio.SaveChangesAsync();
                return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoDTO>(ocorrencia));
            }

            Gasto novaOcorrencia = new()
            {
                GrupoId = recorrencia.GrupoId,
                Descricao = recorrencia.Descricao,
                Valor = valor,
                Pago = false,
                GastoRecorrenteId = recorrencia.Id,
                MesAno = mesOcorrencia,
                ContaMovimentada = recorrencia.ContaMovimentada,
            };

            await _gastoRepositorio.InserirAsync(novaOcorrencia);
            await _gastoRepositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoDTO>(novaOcorrencia));
        }

        public async Task<ResponseDTO<List<VisualizarGastoRecorrenteDTO>>> ObterLista()
        {
            DateTime primeiroDiaMesAtual = new(DateTime.Today.Year, DateTime.Today.Month, 1);
            List<GastoRecorrente> ganhosLista = await _repositorio.ObterAtivosComFimDesdeAsync(primeiroDiaMesAtual);

            return new(StatusCodes.Status200OK, _mapper.Map<List<VisualizarGastoRecorrenteDTO>>(ganhosLista));
        }

        public async Task<ResponseDTO<VisualizarGastoRecorrenteDTO>> ObterPorId(int ganhoId)
        {
            GastoRecorrente? ganhoEncontrado = await _repositorio.ObterPorIdAsync(ganhoId);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Gasto Recorrente não encontrado!");

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGastoRecorrenteDTO>(ganhoEncontrado));
        }
    }
}
