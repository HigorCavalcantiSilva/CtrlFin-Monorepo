namespace Infra.Interfaces.Repositorios
{
    public interface IBaseRepositorio<T> where T : class
    {
        Task<IEnumerable<T>> ObterTodosAsync();
        Task<T?> ObterPorIdAsync(int id);
        Task InserirAsync(T entity);
        Task InserirVariosAsync(List<T> entities);
        void Atualizar(T entity);
        void Remover(T entity);
        void RemoverVarios(List<T> entities);
        Task SaveChangesAsync();
    }
}
