using Aplicacao.DTO.Ganho;
using Aplicacao.Interfaces.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace PersonalFinance_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProjecaoFinanceiraController(IProjecaoFinanceiraServico projecaoFinanceiraServico) : ControllerBase
    {
        private readonly IProjecaoFinanceiraServico _projecaoFinanceiraServico = projecaoFinanceiraServico;

        [HttpGet("ObterFinancasMesAtual")]
        public async Task<IActionResult> ObterFinancasMesAtual()
        {
            var response = await _projecaoFinanceiraServico.ObterFinancasMesAtual();
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterFinancasMesesPosterioresProvisionado")]
        public async Task<IActionResult> ObterFinancasMesesPosterioresProvisionado([FromQuery] int quantidadeMesesProvisionados)
        {
            var response = await _projecaoFinanceiraServico.ObterFinancasMesesPosterioresProvisionado(quantidadeMesesProvisionados);
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterPainelPlanejamento")]
        public async Task<IActionResult> ObterPainelPlanejamento([FromQuery] int quantidadeMesesProvisionados)
        {
            var response = await _projecaoFinanceiraServico.ObterPainelPlanejamento(quantidadeMesesProvisionados);
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterFGTSMesesPosterioresProvisionado")]
        public async Task<IActionResult> ObterFGTSMesesPosterioresProvisionado([FromQuery] int quantidadeMesesProvisionados)
        {
            var response = await _projecaoFinanceiraServico.ObterFGTSMesesPosterioresProvisionado(quantidadeMesesProvisionados);
            return StatusCode(response.Codigo, response);
        }
    }
}
