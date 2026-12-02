using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios
{
    public class GrupoRepositorio : BaseRepositorio<Grupo>, IGrupoRepositorio
    {
        public GrupoRepositorio(AppDbContext context) : base(context) { }

        public async Task<List<Grupo>> ObterAtivosAsync() =>
            await _context.Grupo.AsNoTracking().Where(grupo => grupo.Ativo).ToListAsync();
    }
}
