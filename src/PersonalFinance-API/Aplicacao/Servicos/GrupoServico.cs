using Aplicacao.DTO;
using Aplicacao.DTO.Grupo;
using Aplicacao.Interfaces.Servicos;
using AutoMapper;
using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.AspNetCore.Http;

namespace Aplicacao.Servicos
{
    public class GrupoServico(IGrupoRepositorio repositorio, IMapper mapper) : IGrupoServico
    {
        private readonly IGrupoRepositorio _repositorio = repositorio;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> PertenceAoUsuarioAsync(int grupoId) =>
            await _repositorio.ObterPorIdAsync(grupoId) is not null;

        public async Task<ResponseDTO<VisualizarGrupoDTO>> Atualizar(AtualizarGrupoDTO grupoDTO)
        {
            if (!grupoDTO.Id.HasValue)
                return new(StatusCodes.Status400BadRequest, "ID do registro não informado");

            Grupo? ganhoEncontrado = await _repositorio.ObterPorIdAsync((int)grupoDTO.Id);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            _mapper.Map(grupoDTO, ganhoEncontrado);

            _repositorio.Atualizar(ganhoEncontrado);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGrupoDTO>(ganhoEncontrado));
        }

        public async Task<ResponseDTO<string>> Deletar(int ganhoId)
        {
            Grupo? ganhoEncontrado = await _repositorio.ObterPorIdAsync(ganhoId);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            _repositorio.Remover(ganhoEncontrado);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, "Grupo deletado com sucesso!");
        }

        public async Task<ResponseDTO<VisualizarGrupoDTO>> Inserir(CriarGrupoDTO grupoDTO)
        {
            Grupo ganhoNovo = new();
            _mapper.Map(grupoDTO, ganhoNovo);

            await _repositorio.InserirAsync(ganhoNovo);
            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGrupoDTO>(ganhoNovo));
        }

        public async Task<ResponseDTO<List<VisualizarGrupoDTO>>> ObterLista()
        {
            List<Grupo> ganhosLista = (await _repositorio.ObterTodosAsync())
                .Where(g => g.Ativo)
                .ToList();

            return new(StatusCodes.Status200OK, dados: _mapper.Map<List<VisualizarGrupoDTO>>(ganhosLista));
        }

        public async Task<ResponseDTO<VisualizarGrupoDTO>> ObterPorId(int ganhoId)
        {
            Grupo? ganhoEncontrado = await _repositorio.ObterPorIdAsync(ganhoId);
            if (ganhoEncontrado is null)
                return new(StatusCodes.Status404NotFound, "Grupo não encontrado!");

            return new(StatusCodes.Status200OK, _mapper.Map<VisualizarGrupoDTO>(ganhoEncontrado));
        }
    }
}
