using System.Security.Claims;
using Aplicacao.DTO;
using Aplicacao.DTO.Autenticacao;
using Aplicacao.Interfaces.Servicos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PersonalFinance_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AutenticacaoController(IAutenticacaoServico autenticacaoServico) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] CriarUsuarioDTO usuarioDTO)
        {
            var response = await autenticacaoServico.Cadastrar(usuarioDTO);
            if (response.Codigo is >= 200 and < 300 && response.Dados is not null)
                await IniciarSessaoAsync(response.Dados, usuarioDTO.PermanecerConectado);

            return StatusCode(response.Codigo, response);
        }

        [AllowAnonymous]
        [HttpPost("Entrar")]
        public async Task<IActionResult> Entrar([FromBody] EntrarDTO usuarioDTO)
        {
            var response = await autenticacaoServico.Entrar(usuarioDTO);
            if (response.Codigo is >= 200 and < 300 && response.Dados is not null)
                await IniciarSessaoAsync(response.Dados, usuarioDTO.PermanecerConectado);

            return StatusCode(response.Codigo, response);
        }

        [HttpGet("Me")]
        public async Task<IActionResult> Me()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
                return Unauthorized();

            var response = await autenticacaoServico.ObterPorId(usuarioId);
            return StatusCode(response.Codigo, response);
        }

        [HttpPost("Sair")]
        public async Task<IActionResult> Sair()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new ResponseDTO<string>(StatusCodes.Status200OK, "Sessão encerrada.", "ok"));
        }

        private async Task IniciarSessaoAsync(UsuarioAutenticadoDTO usuario, bool permanecerConectado)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Email),
                new Claim(ClaimTypes.Email, usuario.Email)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var properties = new AuthenticationProperties
            {
                IsPersistent = permanecerConectado,
                AllowRefresh = false,
                ExpiresUtc = DateTimeOffset.UtcNow.Add(permanecerConectado
                    ? TimeSpan.FromDays(7)
                    : TimeSpan.FromHours(12))
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                properties);
        }
    }
}
