namespace Aplicacao.DTO.Autenticacao
{
    public class CriarUsuarioDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string ConfirmacaoSenha { get; set; } = string.Empty;
        public bool PermanecerConectado { get; set; }
    }
}
