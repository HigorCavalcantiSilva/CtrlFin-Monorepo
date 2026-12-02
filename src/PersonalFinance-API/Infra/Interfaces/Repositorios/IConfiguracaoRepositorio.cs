using Dominio.Entidades;

namespace Infra.Interfaces.Repositorios
{
    public interface IConfiguracaoRepositorio : IBaseRepositorio<Configuracao>
    {
        Task<Configuracao?> ObterAtualAsync();
    }
}
