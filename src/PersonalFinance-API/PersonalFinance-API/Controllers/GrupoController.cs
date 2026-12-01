using Aplicacao.DTO.Grupo;
using Aplicacao.Interfaces.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace PersonalFinance_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GrupoController(IGrupoServico grupoServico) : ControllerBase
    {
        private readonly IGrupoServico _grupoServico = grupoServico;

        [HttpGet("ObterGrupoPorId/{grupoId}")]
        public async Task<IActionResult> ObterGrupoPorId([FromRoute] int grupoId)
        {
            var response = await _grupoServico.ObterPorId(grupoId);
            return StatusCode(response.Codigo, response);
        }

        [HttpGet("ObterLista")]
        public async Task<IActionResult> ObterLista()
        {
            var response = await _grupoServico.ObterLista();
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Inserir")]
        public async Task<IActionResult> Inserir([FromBody] CriarGrupoDTO grupoDTO)
        {
            var response = await _grupoServico.Inserir(grupoDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Atualizar")]
        public async Task<IActionResult> Atualizar([FromBody] AtualizarGrupoDTO grupoDTO)
        {
            var response = await _grupoServico.Atualizar(grupoDTO);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Deletar/{grupoId}")]
        public async Task<IActionResult> Deletar([FromRoute] int grupoId)
        {
            var response = await _grupoServico.Deletar(grupoId);
            return StatusCode(response.Codigo, response);
        }
    }
}
