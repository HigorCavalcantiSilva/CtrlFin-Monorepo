using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios
{
    public class GastoRecorrenteRepositorio : BaseRepositorio<GastoRecorrente>, IGastoRecorrenteRepositorio
    {
        public GastoRecorrenteRepositorio(AppDbContext context) : base(context) { }

        public async Task<List<GastoRecorrente>> ObterAtivosPorPeriodoAsync(DateTime inicio, DateTime fimExclusivo)
        {
            DateTime ultimoDia = fimExclusivo.AddDays(-1);
            return await _context.GastoRecorrente
                .AsNoTracking()
                .Where(gasto =>
                    gasto.Ativo &&
                    (gasto.FimMesAno == null || gasto.FimMesAno >= inicio) &&
                    (gasto.InicioMesAno == null || gasto.InicioMesAno <= ultimoDia))
                .OrderBy(gasto => gasto.InicioMesAno)
                .ThenBy(gasto => gasto.Id)
                .ToListAsync();
        }

        public async Task<List<GastoRecorrente>> ObterAtivosComFimDesdeAsync(DateTime inicio) =>
            await _context.GastoRecorrente
                .AsNoTracking()
                .Where(gasto => gasto.Ativo && (gasto.FimMesAno == null || gasto.FimMesAno >= inicio))
                .OrderBy(gasto => gasto.InicioMesAno)
                .ThenBy(gasto => gasto.Id)
                .ToListAsync();
    }
}
