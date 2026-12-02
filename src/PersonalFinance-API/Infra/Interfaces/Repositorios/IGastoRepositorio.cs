using Dominio.Entidades;

namespace Infra.Interfaces.Repositorios
{
    public interface IGastoRepositorio : IBaseRepositorio<Gasto>
    {
        Task<List<Gasto>> ObterPorPeriodoAsync(DateTime inicio, DateTime fimInclusivo);
        Task<List<Gasto>> ObterAtivosDesdeAsync(DateTime inicio);
        Task<Gasto?> ObterOcorrenciaRecorrenteAsync(int gastoRecorrenteId, DateTime inicio, DateTime fimInclusivo);
        Task<List<Gasto>> ObterTodasParcelasPorParcelaInicialId(int parcelaInicialId);
    }
}
