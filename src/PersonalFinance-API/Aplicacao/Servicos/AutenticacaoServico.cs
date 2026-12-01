using Aplicacao.DTO;
using Aplicacao.DTO.Autenticacao;
using Aplicacao.Interfaces.Servicos;
using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Aplicacao.Servicos
{
    public class AutenticacaoServico(
        IUsuarioRepositorio repositorio,
        IPasswordHasher<Usuario> passwordHasher) : IAutenticacaoServico
    {
        private readonly IUsuarioRepositorio _repositorio = repositorio;
        private readonly IPasswordHasher<Usuario> _passwordHasher = passwordHasher;

        public async Task<ResponseDTO<UsuarioAutenticadoDTO>> Cadastrar(CriarUsuarioDTO usuarioDTO)
        {
            var email = usuarioDTO.Email.Trim();
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(usuarioDTO.Senha) ||
                string.IsNullOrWhiteSpace(usuarioDTO.ConfirmacaoSenha))
            {
                return new(StatusCodes.Status400BadRequest, "Informe e-mail, senha e confirmação de senha.");
            }

            if (email.Length > 320)
                return new(StatusCodes.Status400BadRequest, "O e-mail deve ter no máximo 320 caracteres.");

            if (usuarioDTO.Senha != usuarioDTO.ConfirmacaoSenha)
                return new(StatusCodes.Status400BadRequest, "A confirmação de senha não confere.");

            var emailNormalizado = email.ToUpperInvariant();
            if (await _repositorio.EmailExisteAsync(emailNormalizado))
                return new(StatusCodes.Status409Conflict, "Já existe uma conta com este e-mail.");

            var usuario = new Usuario
            {
                Email = email,
                EmailNormalizado = emailNormalizado
            };
            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, usuarioDTO.Senha);

            try
            {
                await _repositorio.CriarComAdocaoDadosLegadosAsync(usuario);
            }
            catch (DbUpdateException)
            {
                return new(StatusCodes.Status409Conflict, "Já existe uma conta com este e-mail.");
            }

            return new(StatusCodes.Status200OK, MapearUsuario(usuario));
        }

        public async Task<ResponseDTO<UsuarioAutenticadoDTO>> Entrar(EntrarDTO usuarioDTO)
        {
            if (string.IsNullOrWhiteSpace(usuarioDTO.Email) || string.IsNullOrWhiteSpace(usuarioDTO.Senha))
                return new(StatusCodes.Status400BadRequest, "Informe e-mail e senha.");

            var emailNormalizado = usuarioDTO.Email.Trim().ToUpperInvariant();
            var usuario = await _repositorio.ObterPorEmailNormalizadoAsync(emailNormalizado);
            if (usuario is null)
                return CredenciaisInvalidas();

            var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, usuarioDTO.Senha);
            if (resultado == PasswordVerificationResult.Failed)
                return CredenciaisInvalidas();

            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.SenhaHash = _passwordHasher.HashPassword(usuario, usuarioDTO.Senha);
                _repositorio.Atualizar(usuario);
                await _repositorio.SaveChangesAsync();
            }

            return new(StatusCodes.Status200OK, MapearUsuario(usuario));
        }

        public async Task<ResponseDTO<UsuarioAutenticadoDTO>> ObterPorId(int usuarioId)
        {
            var usuario = await _repositorio.ObterPorIdAsync(usuarioId);
            if (usuario is null)
                return new(StatusCodes.Status404NotFound, "Usuário não encontrado.");

            return new(StatusCodes.Status200OK, MapearUsuario(usuario));
        }

        private static ResponseDTO<UsuarioAutenticadoDTO> CredenciaisInvalidas() =>
            new(StatusCodes.Status401Unauthorized, "E-mail ou senha inválidos.");

        private static UsuarioAutenticadoDTO MapearUsuario(Usuario usuario) =>
            new() { Id = usuario.Id, Email = usuario.Email };
    }
}
