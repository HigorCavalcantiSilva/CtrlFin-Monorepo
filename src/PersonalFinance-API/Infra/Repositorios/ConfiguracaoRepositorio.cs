using Dominio.Entidades;
using Infra.Interfaces.Repositorios;

namespace Infra.Repositorios
{
    public class ConfiguracaoRepositorio : BaseRepositorio<Configuracao>, IConfiguracaoRepositorio
    {
        public ConfiguracaoRepositorio(AppDbContext context) : base(context) { }
    }
}
