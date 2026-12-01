using Dominio.Entidades;

namespace Infra.Interfaces.Repositorios
{
    public interface IGanhoRecorrenteRepositorio : IBaseRepositorio<GanhoRecorrente>
    {
        Task<double?> ObterValorSalarioMensal();
    }
}
