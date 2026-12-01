using Aplicacao.DTO;
using Aplicacao.Interfaces.Servicos;
using AutoMapper;
using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.AspNetCore.Http;

namespace Aplicacao.Servicos
{
    public class ConfiguracaoServico(IConfiguracaoRepositorio repositorio, IMapper mapper) : IConfiguracaoServico
    {
        private readonly IConfiguracaoRepositorio _repositorio = repositorio;
        private readonly IMapper _mapper = mapper;

        public async Task<ResponseDTO<ConfiguracaoDTO>> SalvarConfiguracao(ConfiguracaoDTO configuracaoDTO)
        {
            Configuracao? configuracaoEncontrada = (await _repositorio.ObterTodosAsync()).FirstOrDefault();
            if (configuracaoEncontrada is null)
            {
                configuracaoEncontrada = _mapper.Map<Configuracao>(configuracaoDTO);
                await _repositorio.InserirAsync(configuracaoEncontrada);
            }
            else
            {
                _mapper.Map(configuracaoDTO, configuracaoEncontrada);
                _repositorio.Atualizar(configuracaoEncontrada);
            }

            await _repositorio.SaveChangesAsync();

            return new(StatusCodes.Status200OK, _mapper.Map<ConfiguracaoDTO>(configuracaoEncontrada));
        }

        public async Task<ResponseDTO<ConfiguracaoDTO>> ObterConfiguracao()
        {
            Configuracao? configuracaoEncontrada = (await _repositorio.ObterTodosAsync()).FirstOrDefault();
            if (configuracaoEncontrada is null)
                return new(StatusCodes.Status400BadRequest, "Configuração não cadastrada!");

            return new(StatusCodes.Status200OK, _mapper.Map<ConfiguracaoDTO>(configuracaoEncontrada));
        }
    }
}
