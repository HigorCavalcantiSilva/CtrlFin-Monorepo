using Dominio.Entidades;

namespace Infra.Interfaces.Repositorios
{
    public interface IGanhoRepositorio : IBaseRepositorio<Ganho>
    {
        Task<List<Ganho>> ObterPorPeriodoAsync(DateTime inicio, DateTime fimInclusivo);
        Task<List<Ganho>> ObterAtivosDesdeAsync(DateTime inicio);
        Task<Ganho?> ObterOcorrenciaRecorrenteAsync(int ganhoRecorrenteId, DateTime inicio, DateTime fimInclusivo);
    }
}
