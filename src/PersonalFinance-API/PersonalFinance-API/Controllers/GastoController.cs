using Aplicacao.DTO.Gasto;
using Aplicacao.Interfaces.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace PersonalFinance_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GastoController(IGastoServico gastoServico) : ControllerBase
    {
        private readonly IGastoServico _gastoServico = gastoServico;

        [HttpGet("ObterGastoPorId/{gastoId}")]
        public async Task<IActionResult> ObterGastoPorId([FromRoute] int gastoId)
        {
            var response = await _gastoServico.ObterPorId(gastoId);
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterLista")]
        public async Task<IActionResult> ObterLista()
        {
            var response = await _gastoServico.ObterLista();
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterListaPorMesAno/{mes}/{ano}")]
        public async Task<IActionResult> ObterListaPorMesAno([FromRoute] int mes, [FromRoute] int ano)
        {
            var response = await _gastoServico.ObterListaPorMesAno(mes, ano);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Inserir")]
        public async Task<IActionResult> Inserir([FromBody] CriarGastoDTO gastoDTO)
        {
            var response = await _gastoServico.Inserir(gastoDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Atualizar")]
        public async Task<IActionResult> Atualizar([FromBody] AtualizarGastoDTO gastoDTO)
        {
            var response = await _gastoServico.Atualizar(gastoDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Deletar/{gastoId}")]
        public async Task<IActionResult> Deletar([FromRoute] int gastoId)
        {
            var response = await _gastoServico.Deletar(gastoId);
            return StatusCode(response.Codigo, response);
        }
    }
}
