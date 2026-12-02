using Dominio.Entidades;

namespace Infra.Interfaces.Repositorios
{
    public interface IGastoRecorrenteRepositorio : IBaseRepositorio<GastoRecorrente>
    {
        Task<List<GastoRecorrente>> ObterAtivosPorPeriodoAsync(DateTime inicio, DateTime fimExclusivo);
        Task<List<GastoRecorrente>> ObterAtivosComFimDesdeAsync(DateTime inicio);
    }
}
