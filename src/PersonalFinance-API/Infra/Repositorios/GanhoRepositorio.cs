using Dominio.Entidades;
using Infra.Interfaces.Repositorios;

namespace Infra.Repositorios
{
    public class GanhoRepositorio : BaseRepositorio<Ganho>, IGanhoRepositorio
    {
        public GanhoRepositorio(AppDbContext context) : base(context) { }
    }
}
