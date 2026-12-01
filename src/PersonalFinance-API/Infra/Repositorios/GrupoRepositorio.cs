using Dominio.Entidades;
using Infra.Interfaces.Repositorios;

namespace Infra.Repositorios
{
    public class GrupoRepositorio : BaseRepositorio<Grupo>, IGrupoRepositorio
    {
        public GrupoRepositorio(AppDbContext context) : base(context) { }
    }
}
