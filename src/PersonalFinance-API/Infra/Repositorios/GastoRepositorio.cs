using Dominio.Entidades;
using Infra.Interfaces.Repositorios;

namespace Infra.Repositorios
{
    public class GastoRepositorio : BaseRepositorio<Gasto>, IGastoRepositorio
    {
        public GastoRepositorio(AppDbContext context) : base(context) { }

        public async Task<List<Gasto>> ObterTodasParcelasPorParcelaInicialId(int parcelaInicialId) =>
            (await ObterTodosAsync()).Where(gasto => gasto.GastoParcelaInicialId  == parcelaInicialId).ToList();
    }
}
