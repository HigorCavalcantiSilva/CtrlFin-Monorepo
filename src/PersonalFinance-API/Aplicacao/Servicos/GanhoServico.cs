using Aplicacao.DTO;
using Aplicacao.DTO.Ganho;
using Aplicacao.Interfaces.Servicos;
using AutoMapper;
using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.AspNetCore.Http;

namespace Aplicacao.Servicos
{
    public class GanhoServico(IGanhoRepositorio repositorio, IMapper mapper, IGrupoServico grupoServico) : IGanhoServico
    {
        private readonly IGanhoRepositorio _repositorio = repositorio;
        private readonly IMapper _mapper = mapper;
        private readonly IGrupoServico _grupoServico = grupoServico;

        public async Task<ResponseDTO<VisualizarGanhoDTO>> Atualizar(AtualizarGanhoDTO ganhoDTO)
        {
            if (!ganhoDTO.Id.HasValue)
                return new(StatusCodes.Status400BadRequest, "ID do registro não informado");

            Ganho? ganhoEncontrado = await _repositorio.ObterPorIdAsync((int)ganhoDTO.Id);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Ganho não encontrado!");

            if (!await _grupoServico.PertenceAoUsuarioAsync(ganhoDTO.GrupoId))
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            _mapper.Map(ganhoDTO, ganhoEncontrado);

            _repositorio.Atualizar(ganhoEncontrado);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoDTO>(ganhoEncontrado));
        }

        public async Task<ResponseDTO<string>> Deletar(int ganhoId)
        {
            Ganho? ganhoEncontrado = await _repositorio.ObterPorIdAsync(ganhoId);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Ganho não encontrado!");

            _repositorio.Remover(ganhoEncontrado);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, "Ganho deletado com sucesso!");
        }

        public async Task<ResponseDTO<VisualizarGanhoDTO>> Inserir(CriarGanhoDTO ganhoDTO)
        {
            if (!await _grupoServico.PertenceAoUsuarioAsync(ganhoDTO.GrupoId))
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            Ganho ganhoNovo = new();
            _mapper.Map(ganhoDTO, ganhoNovo);

            await _repositorio.InserirAsync(ganhoNovo);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoDTO>(ganhoNovo));
        }

        public async Task<ResponseDTO<List<VisualizarGanhoDTO>>> ObterLista()
        {
            DateTime primeiroDiaMesAtual = new(DateTime.Today.Year, DateTime.Today.Month, 1);
            List<Ganho> ganhosLista = await _repositorio.ObterAtivosDesdeAsync(primeiroDiaMesAtual);

            return new(StatusCodes.Status200OK, _mapper.Map<List<VisualizarGanhoDTO>>(ganhosLista));
        }

        public async Task<ResponseDTO<List<VisualizarGanhoDTO>>> ObterListaPorMesAno(int mes, int ano)
        {
            if (mes is < 1 or > 12 || ano is < 1 or > 9999)
                return new(StatusCodes.Status200OK, new List<VisualizarGanhoDTO>());

            DateTime inicio = new(ano, mes, 1);
            DateTime fimInclusivo = ano == 9999 && mes == 12
                ? DateTime.MaxValue
                : inicio.AddMonths(1).AddTicks(-1);
            List<Ganho> ganhosLista = await _repositorio.ObterPorPeriodoAsync(inicio, fimInclusivo);

            return new(StatusCodes.Status200OK, _mapper.Map<List<VisualizarGanhoDTO>>(ganhosLista));
        }

        public async Task<ResponseDTO<VisualizarGanhoDTO>> ObterPorId(int ganhoId)
        {
            Ganho? ganhoEncontrado = await _repositorio.ObterPorIdAsync(ganhoId);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Ganho não encontrado!");

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGanhoDTO>(ganhoEncontrado));
        }
    }
}
