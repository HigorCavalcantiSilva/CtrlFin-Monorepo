using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios
{
    public class ConfiguracaoRepositorio : BaseRepositorio<Configuracao>, IConfiguracaoRepositorio
    {
        public ConfiguracaoRepositorio(AppDbContext context) : base(context) { }

        public async Task<Configuracao?> ObterAtualAsync() =>
            await _context.Configuracao.FirstOrDefaultAsync();
    }
}
