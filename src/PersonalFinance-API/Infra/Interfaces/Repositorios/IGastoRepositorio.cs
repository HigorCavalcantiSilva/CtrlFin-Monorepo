using Dominio.Entidades;

namespace Infra.Interfaces.Repositorios
{
    public interface IGastoRepositorio : IBaseRepositorio<Gasto>
    {
        Task<List<Gasto>> ObterTodasParcelasPorParcelaInicialId(int parcelaInicialId);
    }
}
