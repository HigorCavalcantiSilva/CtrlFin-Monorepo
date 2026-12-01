using Aplicacao.DTO;

namespace Aplicacao.Interfaces.Servicos
{
    public interface IConfiguracaoServico
    {
        Task<ResponseDTO<ConfiguracaoDTO>> ObterConfiguracao();
        Task<ResponseDTO<ConfiguracaoDTO>> SalvarConfiguracao(ConfiguracaoDTO configuracaoDTO);
    }
}
