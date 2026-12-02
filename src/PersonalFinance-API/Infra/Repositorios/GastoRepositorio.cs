using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios
{
    public class GastoRepositorio : BaseRepositorio<Gasto>, IGastoRepositorio
    {
        public GastoRepositorio(AppDbContext context) : base(context) { }

        public async Task<List<Gasto>> ObterPorPeriodoAsync(DateTime inicio, DateTime fimInclusivo) =>
            await _context.Gasto
                .AsNoTracking()
                .Where(gasto => gasto.MesAno >= inicio && gasto.MesAno <= fimInclusivo)
                .ToListAsync();

        public async Task<List<Gasto>> ObterAtivosDesdeAsync(DateTime inicio) =>
            await _context.Gasto
                .AsNoTracking()
                .Where(gasto => gasto.Ativo && gasto.MesAno >= inicio)
                .OrderBy(gasto => gasto.GastoParcelaInicialId ?? gasto.Id)
                .ThenBy(gasto => gasto.AtualParcela ?? (gasto.GastoParcelaInicialId == null ? 1 : gasto.Id))
                .ToListAsync();

        public async Task<Gasto?> ObterOcorrenciaRecorrenteAsync(
            int gastoRecorrenteId,
            DateTime inicio,
            DateTime fimInclusivo) =>
            await _context.Gasto.FirstOrDefaultAsync(gasto =>
                gasto.GastoRecorrenteId == gastoRecorrenteId &&
                gasto.MesAno >= inicio &&
                gasto.MesAno <= fimInclusivo);

        public async Task<List<Gasto>> ObterTodasParcelasPorParcelaInicialId(int parcelaInicialId) =>
            await _context.Gasto
                .Where(gasto => gasto.GastoParcelaInicialId == parcelaInicialId)
                .ToListAsync();
    }
}
