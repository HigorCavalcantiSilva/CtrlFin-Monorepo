using Aplicacao.DTO.GastoRecorrente;
using Aplicacao.Interfaces.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace PersonalFinance_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GastoRecorrenteController(IGastoRecorrenteServico gastoRecorrenteServico) : ControllerBase
    {
        private readonly IGastoRecorrenteServico _gastoRecorrenteServico = gastoRecorrenteServico;

        [HttpGet("ObterGastoRecorrentePorId/{gastoRecorrenteId}")]
        public async Task<IActionResult> ObterGastoRecorrentePorId([FromRoute] int gastoRecorrenteId)
        {
            var response = await _gastoRecorrenteServico.ObterPorId(gastoRecorrenteId);
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterLista")]
        public async Task<IActionResult> ObterLista()
        {
            var response = await _gastoRecorrenteServico.ObterLista();
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Inserir")]
        public async Task<IActionResult> Inserir([FromBody] CriarGastoRecorrenteDTO gastoRecorrenteDTO)
        {
            var response = await _gastoRecorrenteServico.Inserir(gastoRecorrenteDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Atualizar")]
        public async Task<IActionResult> Atualizar([FromBody] AtualizarGastoRecorrenteDTO gastoRecorrenteDTO)
        {
            var response = await _gastoRecorrenteServico.Atualizar(gastoRecorrenteDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("RegistrarOcorrencia/{gastoRecorrenteId}")]
        public async Task<IActionResult> RegistrarOcorrencia(
            [FromRoute] int gastoRecorrenteId,
            [FromQuery] int mes,
            [FromQuery] int ano,
            [FromQuery] bool pago)
        {
            var response = await _gastoRecorrenteServico.RegistrarOcorrencia(gastoRecorrenteId, mes, ano, pago);
            return StatusCode(response.Codigo, response);
        }

        [HttpPut("AtualizarValorOcorrencia/{gastoRecorrenteId}")]
        public async Task<IActionResult> AtualizarValorOcorrencia(
            [FromRoute] int gastoRecorrenteId,
            [FromQuery] int mes,
            [FromQuery] int ano,
            [FromQuery] double valor)
        {
            var response = await _gastoRecorrenteServico.AtualizarValorOcorrencia(
                gastoRecorrenteId,
                mes,
                ano,
                valor);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Deletar/{gastoRecorrenteId}")]
        public async Task<IActionResult> Deletar([FromRoute] int gastoRecorrenteId)
        {
            var response = await _gastoRecorrenteServico.Deletar(gastoRecorrenteId);
            return StatusCode(response.Codigo, response);
        }
    }
}
