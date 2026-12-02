using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios
{
    public class GanhoRepositorio : BaseRepositorio<Ganho>, IGanhoRepositorio
    {
        public GanhoRepositorio(AppDbContext context) : base(context) { }

        public async Task<List<Ganho>> ObterPorPeriodoAsync(DateTime inicio, DateTime fimInclusivo) =>
            await _context.Ganho
                .AsNoTracking()
                .Where(ganho => ganho.MesAno >= inicio && ganho.MesAno <= fimInclusivo)
                .ToListAsync();

        public async Task<List<Ganho>> ObterAtivosDesdeAsync(DateTime inicio) =>
            await _context.Ganho
                .AsNoTracking()
                .Where(ganho => ganho.Ativo && ganho.MesAno >= inicio)
                .OrderBy(ganho => ganho.MesAno)
                .ThenBy(ganho => ganho.Id)
                .ToListAsync();

        public async Task<Ganho?> ObterOcorrenciaRecorrenteAsync(
            int ganhoRecorrenteId,
            DateTime inicio,
            DateTime fimInclusivo) =>
            await _context.Ganho.FirstOrDefaultAsync(ganho =>
                ganho.GanhoRecorrenteId == ganhoRecorrenteId &&
                ganho.MesAno >= inicio &&
                ganho.MesAno <= fimInclusivo);
    }
}
