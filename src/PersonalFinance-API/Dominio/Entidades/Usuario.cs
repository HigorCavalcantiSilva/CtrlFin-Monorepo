namespace Dominio.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string EmailNormalizado { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public Configuracao? Configuracao { get; set; }
    }
}
