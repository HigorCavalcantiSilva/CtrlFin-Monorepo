using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios
{
    public class GanhoRecorrenteRepositorio : BaseRepositorio<GanhoRecorrente>, IGanhoRecorrenteRepositorio
    {
        public GanhoRecorrenteRepositorio(AppDbContext context) : base(context) { }

        public async Task<double?> ObterValorSalarioMensal() =>
            await _context.GanhoRecorrente
                .AsNoTracking()
                .Where(g => g.Ativo && g.Grupo != null && g.Grupo.Nome == "Salário")
                .Select(g => (double?)g.Valor)
                .FirstOrDefaultAsync();
    }
}
