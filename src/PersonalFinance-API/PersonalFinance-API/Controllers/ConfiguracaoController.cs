using Aplicacao.DTO;
using Aplicacao.Interfaces.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace PersonalFinance_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ConfiguracaoController(IConfiguracaoServico configuracaoServico) : ControllerBase
    {
        private readonly IConfiguracaoServico _configuracaoServico = configuracaoServico;

        [HttpGet("ObterConfiguracao")]
        public async Task<IActionResult> ObterConfiguracao()
        {
            var response = await _configuracaoServico.ObterConfiguracao();
            return StatusCode(response.Codigo, response);
        }

        [HttpPut("SalvarConfiguracao")]
        public async Task<IActionResult> SalvarConfiguracao(ConfiguracaoDTO configuracaoDTO)
        {
            var response = await _configuracaoServico.SalvarConfiguracao(configuracaoDTO);
            return StatusCode(response.Codigo, response);
        }
    }
}
