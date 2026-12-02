using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios
{
    public class GanhoRecorrenteRepositorio : BaseRepositorio<GanhoRecorrente>, IGanhoRecorrenteRepositorio
    {
        public GanhoRecorrenteRepositorio(AppDbContext context) : base(context) { }

        public async Task<List<GanhoRecorrente>> ObterAtivosPorPeriodoAsync(DateTime inicio, DateTime fimExclusivo)
        {
            DateTime ultimoDia = fimExclusivo.AddDays(-1);
            return await _context.GanhoRecorrente
                .AsNoTracking()
                .Where(ganho =>
                    ganho.Ativo &&
                    (ganho.FimMesAno == null || ganho.FimMesAno >= inicio) &&
                    (ganho.InicioMesAno == null || ganho.InicioMesAno <= ultimoDia))
                .OrderBy(ganho => ganho.InicioMesAno)
                .ThenBy(ganho => ganho.Id)
                .ToListAsync();
        }

        public async Task<List<GanhoRecorrente>> ObterAtivosComFimDesdeAsync(DateTime inicio) =>
            await _context.GanhoRecorrente
                .AsNoTracking()
                .Where(ganho => ganho.Ativo && (ganho.FimMesAno == null || ganho.FimMesAno >= inicio))
                .OrderBy(ganho => ganho.InicioMesAno)
                .ThenBy(ganho => ganho.Id)
                .ToListAsync();

        public async Task<double?> ObterValorSalarioMensal() =>
            await _context.GanhoRecorrente
                .AsNoTracking()
                .Where(g => g.Ativo && g.Grupo != null && g.Grupo.Nome == "Salário")
                .Select(g => (double?)g.Valor)
                .FirstOrDefaultAsync();
    }
}
