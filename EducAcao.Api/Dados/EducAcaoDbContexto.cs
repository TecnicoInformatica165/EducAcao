using EducAcao.Core.Entidades;
using Microsoft.EntityFrameworkCore;

namespace EducAcao.Api.Dados;

public class EducAcaoDbContexto(DbContextOptions<EducAcaoDbContexto> opcoesContexto) : DbContext(opcoesContexto)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cargo> Cargos => Set<Cargo>();
    public DbSet<Atividade> Atividades => Set<Atividade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entidade =>
        {
            entidade.HasKey(u => u.Id);

            entidade.Property(u => u.Nome)
                .IsRequired()
                .HasMaxLength(255);

            entidade.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255);
            entidade.HasIndex(u => u.Email)
                .IsUnique();

            entidade.Property(u => u.Senha)
                .IsRequired()
                .HasMaxLength(255);

            entidade.Property(u => u.Nascimento)
                .IsRequired();

            entidade.HasMany(u => u.Cargos)
                .WithMany(c => c.Usuarios)
                .UsingEntity(j => j.ToTable("UsuarioCargos"));
        });

        modelBuilder.Entity<Cargo>(entidade =>
        {
            entidade.HasKey(c => c.Id);

            entidade.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(255);
            entidade.HasIndex(c => c.Nome)
                .IsUnique();
        });

        modelBuilder.Entity<Atividade>(entidade =>
        {
            entidade.HasKey(a => a.Id);

            entidade.HasIndex(a => a.Titulo)
                .HasDatabaseName("IX_Atividades_Titulo");

            entidade.HasOne(a => a.Admin)
                .WithMany(u => u.AtividadesAdmin)
                .HasForeignKey(a => a.AdminId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entidade.HasOne(a => a.Provedor)
                .WithMany(u => u.AtividadesProvedor)
                .HasForeignKey(a => a.ProvedorId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}