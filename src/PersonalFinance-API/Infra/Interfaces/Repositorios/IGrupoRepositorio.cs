using Dominio.Entidades;

namespace Infra.Interfaces.Repositorios
{
    public interface IGrupoRepositorio : IBaseRepositorio<Grupo>
    {
        Task<List<Grupo>> ObterAtivosAsync();
    }
}
