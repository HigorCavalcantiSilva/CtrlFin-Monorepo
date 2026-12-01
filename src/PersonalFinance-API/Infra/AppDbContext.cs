using Dominio.Entidades;
using Infra.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class AppDbContext(
        DbContextOptions<AppDbContext> options,
        IUsuarioAtual usuarioAtual) : DbContext(options)
    {
        private readonly IUsuarioAtual _usuarioAtual = usuarioAtual;

        private int? UsuarioAtualId => _usuarioAtual.Id;

        public DbSet<Configuracao> Configuracao => Set<Configuracao>();
        public DbSet<Grupo> Grupo => Set<Grupo>();
        public DbSet<Ganho> Ganho => Set<Ganho>();
        public DbSet<Gasto> Gasto => Set<Gasto>();
        public DbSet<GanhoRecorrente> GanhoRecorrente => Set<GanhoRecorrente>();
        public DbSet<GastoRecorrente> GastoRecorrente => Set<GastoRecorrente>();
        public DbSet<Usuario> Usuario => Set<Usuario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigurarIds(modelBuilder);

            modelBuilder.Entity<Ganho>()
                .Property(p => p.ContaMovimentada)
                .HasConversion<string>();

            modelBuilder.Entity<GanhoRecorrente>()
                .Property(p => p.ContaMovimentada)
                .HasConversion<string>();

            modelBuilder.Entity<Gasto>()
                .Property(p => p.ContaMovimentada)
                .HasConversion<string>();

            modelBuilder.Entity<GastoRecorrente>()
                .Property(p => p.ContaMovimentada)
                .HasConversion<string>();

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.Property(p => p.Id).UseIdentityColumn();
                entity.Property(p => p.Email).HasMaxLength(320).IsRequired();
                entity.Property(p => p.EmailNormalizado).HasMaxLength(320).IsRequired();
                entity.Property(p => p.SenhaHash).HasMaxLength(512).IsRequired();
                entity.HasIndex(p => p.EmailNormalizado).IsUnique();
            });

            modelBuilder.Entity<Configuracao>()
                .HasOne(p => p.Usuario)
                .WithOne(p => p.Configuracao)
                .HasForeignKey<Configuracao>(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Grupo>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.UsuarioId);
            modelBuilder.Entity<Ganho>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.UsuarioId);
            modelBuilder.Entity<Gasto>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.UsuarioId);
            modelBuilder.Entity<Gasto>()
                .HasOne(p => p.GastoParcelaInicial)
                .WithMany()
                .HasForeignKey(p => p.GastoParcelaInicialId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Ganho>()
                .HasOne<GanhoRecorrente>()
                .WithMany()
                .HasForeignKey(p => p.GanhoRecorrenteId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Gasto>()
                .HasOne<GastoRecorrente>()
                .WithMany()
                .HasForeignKey(p => p.GastoRecorrenteId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Ganho>()
                .HasIndex(p => new { p.GanhoRecorrenteId, p.MesAno })
                .IsUnique()
                .HasFilter("\"GanhoRecorrenteId\" IS NOT NULL");
            modelBuilder.Entity<Gasto>()
                .HasIndex(p => new { p.GastoRecorrenteId, p.MesAno })
                .IsUnique()
                .HasFilter("\"GastoRecorrenteId\" IS NOT NULL");
            modelBuilder.Entity<GanhoRecorrente>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.UsuarioId);
            modelBuilder.Entity<GastoRecorrente>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.UsuarioId);

            modelBuilder.Entity<Configuracao>()
                .HasQueryFilter(p => UsuarioAtualId != null && p.UsuarioId == UsuarioAtualId);
            modelBuilder.Entity<Grupo>()
                .HasQueryFilter(p => UsuarioAtualId != null && p.UsuarioId == UsuarioAtualId);
            modelBuilder.Entity<Ganho>()
                .HasQueryFilter(p => UsuarioAtualId != null && p.UsuarioId == UsuarioAtualId);
            modelBuilder.Entity<Gasto>()
                .HasQueryFilter(p => UsuarioAtualId != null && p.UsuarioId == UsuarioAtualId);
            modelBuilder.Entity<GanhoRecorrente>()
                .HasQueryFilter(p => UsuarioAtualId != null && p.UsuarioId == UsuarioAtualId);
            modelBuilder.Entity<GastoRecorrente>()
                .HasQueryFilter(p => UsuarioAtualId != null && p.UsuarioId == UsuarioAtualId);

        }

        public override int SaveChanges()
        {
            AplicarProprietarioAtual(UsuarioAtualId);
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AplicarProprietarioAtual(UsuarioAtualId);
            return base.SaveChangesAsync(cancellationToken);
        }

        internal Task<int> SaveChangesParaUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default)
        {
            AplicarProprietarioAtual(usuarioId);
            return base.SaveChangesAsync(cancellationToken);
        }

        private void AplicarProprietarioAtual(int? usuarioId)
        {
            foreach (var entry in ChangeTracker.Entries<IUsuarioPossuido>())
            {
                if (entry.State == EntityState.Added)
                {
                    if (usuarioId is null)
                        throw new InvalidOperationException("É necessário autenticar para criar dados financeiros.");

                    entry.Entity.UsuarioId = usuarioId;
                    continue;
                }

                if (entry.State is not (EntityState.Modified or EntityState.Deleted))
                    continue;

                var proprietarioOriginal = (int?)entry.Property(nameof(IUsuarioPossuido.UsuarioId)).OriginalValue;
                if (usuarioId is null || entry.Entity.UsuarioId != usuarioId || proprietarioOriginal != usuarioId)
                    throw new UnauthorizedAccessException("Não é permitido alterar dados de outro usuário.");
            }
        }

        private static void ConfigurarIds(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Configuracao>()
                .Property(p => p.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<Grupo>()
                .Property(p => p.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<Ganho>()
                .Property(p => p.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<Gasto>()
                .Property(p => p.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<GanhoRecorrente>()
                .Property(p => p.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<GastoRecorrente>()
                .Property(p => p.Id)
                .UseIdentityColumn();
        }
    }
}