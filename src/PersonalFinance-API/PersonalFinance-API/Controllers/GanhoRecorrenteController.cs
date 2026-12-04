using Aplicacao.DTO.GanhoRecorrente;
using Aplicacao.Interfaces.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace PersonalFinance_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GanhoRecorrenteController(IGanhoRecorrenteServico ganhoRecorrenteServico) : ControllerBase
    {
        private readonly IGanhoRecorrenteServico _ganhoRecorrenteServico = ganhoRecorrenteServico;

        [HttpGet("ObterGanhoRecorrentePorId/{ganhoRecorrenteId}")]
        public async Task<IActionResult> ObterGanhoRecorrentePorId([FromRoute] int ganhoRecorrenteId)
        {
            var response = await _ganhoRecorrenteServico.ObterPorId(ganhoRecorrenteId);
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterLista")]
        public async Task<IActionResult> ObterLista()
        {
            var response = await _ganhoRecorrenteServico.ObterLista();
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Inserir")]
        public async Task<IActionResult> Inserir([FromBody] CriarGanhoRecorrenteDTO ganhoRecorrenteDTO)
        {
            var response = await _ganhoRecorrenteServico.Inserir(ganhoRecorrenteDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Atualizar")]
        public async Task<IActionResult> Atualizar([FromBody] AtualizarGanhoRecorrenteDTO ganhoRecorrenteDTO)
        {
            var response = await _ganhoRecorrenteServico.Atualizar(ganhoRecorrenteDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("RegistrarOcorrencia/{ganhoRecorrenteId}")]
        public async Task<IActionResult> RegistrarOcorrencia(
            [FromRoute] int ganhoRecorrenteId,
            [FromQuery] int mes,
            [FromQuery] int ano,
            [FromQuery] bool recebido)
        {
            var response = await _ganhoRecorrenteServico.RegistrarOcorrencia(ganhoRecorrenteId, mes, ano, recebido);
            return StatusCode(response.Codigo, response);
        }

        [HttpPut("AtualizarValorOcorrencia/{ganhoRecorrenteId}")]
        public async Task<IActionResult> AtualizarValorOcorrencia(
            [FromRoute] int ganhoRecorrenteId,
            [FromQuery] int mes,
            [FromQuery] int ano,
            [FromQuery] double valor)
        {
            var response = await _ganhoRecorrenteServico.AtualizarValorOcorrencia(
                ganhoRecorrenteId,
                mes,
                ano,
                valor);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Deletar/{ganhoRecorrenteId}")]
        public async Task<IActionResult> Deletar([FromRoute] int ganhoRecorrenteId)
        {
            var response = await _ganhoRecorrenteServico.Deletar(ganhoRecorrenteId);
            return StatusCode(response.Codigo, response);
        }
    }
}
