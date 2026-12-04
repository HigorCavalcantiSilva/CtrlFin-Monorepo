using Aplicacao.DTO;
using Aplicacao.DTO.Ganho;
using Aplicacao.DTO.GanhoRecorrente;
using Aplicacao.Interfaces.Servicos;
using AutoMapper;
using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.AspNetCore.Http;

namespace Aplicacao.Servicos
{
    public class GanhoRecorrenteServico(
        IGanhoRecorrenteRepositorio repositorio,
        IGanhoRepositorio ganhoRepositorio,
        IMapper mapper,
        IGrupoServico grupoServico) : IGanhoRecorrenteServico
    {
        private readonly IGanhoRecorrenteRepositorio _repositorio = repositorio;
        private readonly IGanhoRepositorio _ganhoRepositorio = ganhoRepositorio;
        private readonly IMapper _mapper = mapper;
        private readonly IGrupoServico _grupoServico = grupoServico;

        public async Task<ResponseDTO<VisualizarGanhoRecorrenteDTO>> Atualizar(AtualizarGanhoRecorrenteDTO ganhoRecorrenteDTO)
        {
            if (!ganhoRecorrenteDTO.Id.HasValue)
                return new(StatusCodes.Status400BadRequest, "ID do registro não informado");

            GanhoRecorrente? ganhoEncontrado = await _repositorio.ObterPorIdAsync((int)ganhoRecorrenteDTO.Id);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Ganho Recorrente não encontrado!");

            if (!await _grupoServico.PertenceAoUsuarioAsync(ganhoRecorrenteDTO.GrupoId))
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            _mapper.Map(ganhoRecorrenteDTO, ganhoEncontrado);

            _repositorio.Atualizar(ganhoEncontrado);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoRecorrenteDTO>(ganhoEncontrado));
        }

        public async Task<ResponseDTO<string>> Deletar(int ganhoId)
        {
            GanhoRecorrente? ganhoEncontrado = await _repositorio.ObterPorIdAsync(ganhoId);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Ganho Recorrente não encontrado!");

            _repositorio.Remover(ganhoEncontrado);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, "Ganho Recorrente deletado com sucesso!");
        }

        public async Task<ResponseDTO<VisualizarGanhoRecorrenteDTO>> Inserir(CriarGanhoRecorrenteDTO ganhoRecorrenteDTO)
        {
            if (!await _grupoServico.PertenceAoUsuarioAsync(ganhoRecorrenteDTO.GrupoId))
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            GanhoRecorrente ganhoNovo = new();
            _mapper.Map(ganhoRecorrenteDTO, ganhoNovo);

            await _repositorio.InserirAsync(ganhoNovo);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoRecorrenteDTO>(ganhoNovo));
        }

        public async Task<ResponseDTO<VisualizarGanhoDTO>> RegistrarOcorrencia(int ganhoRecorrenteId, int mes, int ano, bool recebido)
        {
            if (mes is < 1 or > 12 || ano is < 1 or > 9999)
                return new(StatusCodes.Status400BadRequest, "Mês ou ano inválido.");

            GanhoRecorrente? recorrencia = await _repositorio.ObterPorIdAsync(ganhoRecorrenteId);
            if (recorrencia is null)
                return new(StatusCodes.Status404NotFound, "Ganho recorrente não encontrado.");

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

            Ganho? ocorrenciaExistente = await _ganhoRepositorio.ObterOcorrenciaRecorrenteAsync(
                ganhoRecorrenteId,
                mesOcorrencia,
                fimMesOcorrencia);
            if (ocorrenciaExistente is not null)
            {
                ocorrenciaExistente.Recebido = recebido;
                _ganhoRepositorio.Atualizar(ocorrenciaExistente);
                await _ganhoRepositorio.SaveChangesAsync();
                return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoDTO>(ocorrenciaExistente));
            }

            Ganho ganho = new()
            {
                GrupoId = recorrencia.GrupoId,
                Descricao = recorrencia.Descricao,
                Valor = recorrencia.Valor,
                Recebido = recebido,
                GanhoRecorrenteId = recorrencia.Id,
                MesAno = mesOcorrencia,
                ContaMovimentada = recorrencia.ContaMovimentada,
            };

            await _ganhoRepositorio.InserirAsync(ganho);
            await _ganhoRepositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoDTO>(ganho));
        }

        public async Task<ResponseDTO<VisualizarGanhoDTO>> AtualizarValorOcorrencia(
            int ganhoRecorrenteId,
            int mes,
            int ano,
            double valor)
        {
            if (mes is < 1 or > 12 || ano is < 1 or > 9999)
                return new(StatusCodes.Status400BadRequest, "Mês ou ano inválido.");
            if (!double.IsFinite(valor) || valor <= 0)
                return new(StatusCodes.Status400BadRequest, "O valor deve ser maior que zero.");

            GanhoRecorrente? recorrencia = await _repositorio.ObterPorIdAsync(ganhoRecorrenteId);
            if (recorrencia is null)
                return new(StatusCodes.Status404NotFound, "Ganho recorrente não encontrado.");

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

            Ganho? ocorrencia = await _ganhoRepositorio.ObterOcorrenciaRecorrenteAsync(
                ganhoRecorrenteId,
                mesOcorrencia,
                fimMesOcorrencia);
            if (ocorrencia is not null)
            {
                ocorrencia.Valor = valor;
                await _ganhoRepositorio.SaveChangesAsync();
                return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoDTO>(ocorrencia));
            }

            Ganho novaOcorrencia = new()
            {
                GrupoId = recorrencia.GrupoId,
                Descricao = recorrencia.Descricao,
                Valor = valor,
                Recebido = false,
                GanhoRecorrenteId = recorrencia.Id,
                MesAno = mesOcorrencia,
                ContaMovimentada = recorrencia.ContaMovimentada,
            };

            await _ganhoRepositorio.InserirAsync(novaOcorrencia);
            await _ganhoRepositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoDTO>(novaOcorrencia));
        }

        public async Task<ResponseDTO<List<VisualizarGanhoRecorrenteDTO>>> ObterLista()
        {
            DateTime primeiroDiaMesAtual = new(DateTime.Today.Year, DateTime.Today.Month, 1);
            List<GanhoRecorrente> ganhosLista = await _repositorio.ObterAtivosComFimDesdeAsync(primeiroDiaMesAtual);

            return new(StatusCodes.Status200OK, _mapper.Map<List<VisualizarGanhoRecorrenteDTO>>(ganhosLista));
        }

        public async Task<ResponseDTO<VisualizarGanhoRecorrenteDTO>> ObterPorId(int ganhoId)
        {
            GanhoRecorrente? ganhoEncontrado = await _repositorio.ObterPorIdAsync(ganhoId);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Ganho Recorrente não encontrado!");

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoRecorrenteDTO>(ganhoEncontrado));
        }

        public async Task<double?> ObterSalarioMensal() =>
            await _repositorio.ObterValorSalarioMensal();
    }
}
