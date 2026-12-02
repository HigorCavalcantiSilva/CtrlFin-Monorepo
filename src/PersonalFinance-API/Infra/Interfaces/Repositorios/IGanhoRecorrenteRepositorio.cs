using Dominio.Entidades;

namespace Infra.Interfaces.Repositorios
{
    public interface IGanhoRecorrenteRepositorio : IBaseRepositorio<GanhoRecorrente>
    {
        Task<List<GanhoRecorrente>> ObterAtivosPorPeriodoAsync(DateTime inicio, DateTime fimExclusivo);
        Task<List<GanhoRecorrente>> ObterAtivosComFimDesdeAsync(DateTime inicio);
        Task<double?> ObterValorSalarioMensal();
    }
}
