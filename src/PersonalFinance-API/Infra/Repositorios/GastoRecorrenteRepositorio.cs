using Dominio.Entidades;
using Infra.Interfaces.Repositorios;

namespace Infra.Repositorios
{
    public class GastoRecorrenteRepositorio : BaseRepositorio<GastoRecorrente>, IGastoRecorrenteRepositorio
    {
        public GastoRecorrenteRepositorio(AppDbContext context) : base(context) { }
    }
}
