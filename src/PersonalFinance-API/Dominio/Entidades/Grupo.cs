namespace Dominio.Entidades
{
    public class Grupo : IUsuarioPossuido
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
    }
}
