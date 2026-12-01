using Aplicacao.DTO.Ganho;
using Aplicacao.Interfaces.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace PersonalFinance_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GanhoController(IGanhoServico ganhoServico) : ControllerBase
    {
        private readonly IGanhoServico _ganhoServico = ganhoServico;

        [HttpGet("ObterGanhoPorId/{ganhoId}")]
        public async Task<IActionResult> ObterGanhoPorId([FromRoute] int ganhoId)
        {
            var response = await _ganhoServico.ObterPorId(ganhoId);
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterLista")]
        public async Task<IActionResult> ObterLista()
        {
            var response = await _ganhoServico.ObterLista();
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterListaPorMesAno/{mes}/{ano}")]
        public async Task<IActionResult> ObterListaPorMesAno([FromRoute] int mes, [FromRoute] int ano)
        {
            var response = await _ganhoServico.ObterListaPorMesAno(mes, ano);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Inserir")]
        public async Task<IActionResult> Inserir([FromBody] CriarGanhoDTO ganhoDTO)
        {
            var response = await _ganhoServico.Inserir(ganhoDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Atualizar")]
        public async Task<IActionResult> Atualizar([FromBody] AtualizarGanhoDTO ganhoDTO)
        {
            var response = await _ganhoServico.Atualizar(ganhoDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Deletar/{ganhoId}")]
        public async Task<IActionResult> Deletar([FromRoute] int ganhoId)
        {
            var response = await _ganhoServico.Deletar(ganhoId);
            return StatusCode(response.Codigo, response);
        }
    }
}
