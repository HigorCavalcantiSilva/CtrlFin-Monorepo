using System.Data;
using Dominio.Entidades;
using Infra.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositorios
{
    public class UsuarioRepositorio(AppDbContext context)
        : BaseRepositorio<Usuario>(context), IUsuarioRepositorio
    {
        public Task<bool> EmailExisteAsync(string emailNormalizado) =>
            _context.Usuario.AnyAsync(usuario => usuario.EmailNormalizado == emailNormalizado);

        public Task<Usuario?> ObterPorEmailNormalizadoAsync(string emailNormalizado) =>
            _context.Usuario.FirstOrDefaultAsync(usuario => usuario.EmailNormalizado == emailNormalizado);

        public async Task<Usuario> CriarComAdocaoDadosLegadosAsync(Usuario usuario)
        {
            await using var transacao = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var primeiroUsuario = !await _context.Usuario.AnyAsync();

            await _context.Usuario.AddAsync(usuario);
            await _context.SaveChangesAsync();

            if (primeiroUsuario)
            {
                await AdotarDadosSemProprietarioAsync(_context.Grupo, usuario.Id);
                await AdotarDadosSemProprietarioAsync(_context.Ganho, usuario.Id);
                await AdotarDadosSemProprietarioAsync(_context.Gasto, usuario.Id);
                await AdotarDadosSemProprietarioAsync(_context.GanhoRecorrente, usuario.Id);
                await AdotarDadosSemProprietarioAsync(_context.GastoRecorrente, usuario.Id);
                await AdotarDadosSemProprietarioAsync(_context.Configuracao, usuario.Id);
            }

            var possuiConfiguracao = await _context.Configuracao
                .IgnoreQueryFilters()
                .AnyAsync(configuracao => configuracao.UsuarioId == usuario.Id);
            if (!possuiConfiguracao)
            {
                await _context.Configuracao.AddAsync(new Configuracao
                {
                    UsuarioId = usuario.Id,
                    FgtsPorcentagemJurosMensal = 0.0000402417,
                    FgtsPorcentagemSalario = 8,
                    DataUltimaAtualizacaoValores = DateTime.Now
                });
                await _context.SaveChangesParaUsuarioAsync(usuario.Id);
            }

            await transacao.CommitAsync();
            return usuario;
        }

        private static Task<int> AdotarDadosSemProprietarioAsync<TEntity>(
            IQueryable<TEntity> dados,
            int usuarioId) where TEntity : class, IUsuarioPossuido =>
            dados.IgnoreQueryFilters()
                .Where(registro => registro.UsuarioId == null)
                .ExecuteUpdateAsync(atualizacao => atualizacao.SetProperty(registro => registro.UsuarioId, usuarioId));
    }
}
