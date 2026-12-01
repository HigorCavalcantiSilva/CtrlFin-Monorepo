using Dominio.Entidades;

namespace Infra.Interfaces.Repositorios
{
    public interface IUsuarioRepositorio : IBaseRepositorio<Usuario>
    {
        Task<bool> EmailExisteAsync(string emailNormalizado);
        Task<Usuario?> ObterPorEmailNormalizadoAsync(string emailNormalizado);
        Task<Usuario> CriarComAdocaoDadosLegadosAsync(Usuario usuario);
    }
}
