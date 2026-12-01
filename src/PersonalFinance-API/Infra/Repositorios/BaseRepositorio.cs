using Infra.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios
{
    public class BaseRepositorio<T> : IBaseRepositorio<T> where T : class
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public BaseRepositorio(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<IEnumerable<T>> ObterTodosAsync() => await _dbSet.ToListAsync();

        public async Task<T?> ObterPorIdAsync(int id) =>
            await _dbSet.FirstOrDefaultAsync(entity => EF.Property<int>(entity, "Id") == id);

        public async Task InserirAsync(T entity) => await _dbSet.AddAsync(entity);
        public async Task InserirVariosAsync(List<T> entities) => await _dbSet.AddRangeAsync(entities);

        public void Atualizar(T entity) => _dbSet.Update(entity);

        public void Remover(T entity) => _dbSet.Remove(entity);
        public void RemoverVarios(List<T> entities) => _dbSet.RemoveRange(entities);

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
