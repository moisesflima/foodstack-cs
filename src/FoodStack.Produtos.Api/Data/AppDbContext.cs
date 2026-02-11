using Microsoft.EntityFrameworkCore;
using FoodStack.Produtos.Api.Models.Entities;

namespace FoodStack.Produtos.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Produto> Produtos { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Produto configuration
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.ToTable("Produtos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Descricao).HasMaxLength(1000);
            entity.Property(e => e.Preco).IsRequired().HasColumnType("decimal(10,2)");
            entity.Property(e => e.Categoria).HasMaxLength(50).HasConversion<string>();
            entity.Property(e => e.RestauranteId).IsRequired();
            entity.Property(e => e.ImagemUrl).HasMaxLength(500);
            entity.Property(e => e.Disponivel).HasDefaultValue(true);
            entity.Property(e => e.DataCriacao).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.DataAtualizacao).HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.RestauranteId).HasDatabaseName("IX_Produtos_RestauranteId");
            entity.HasIndex(e => e.Categoria).HasDatabaseName("IX_Produtos_Categoria");
        });

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Password).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Role).HasMaxLength(50).HasDefaultValue("USER");
            entity.Property(e => e.Enabled).HasDefaultValue(true);
            entity.Property(e => e.AccountNonExpired).HasDefaultValue(true);
            entity.Property(e => e.AccountNonLocked).HasDefaultValue(true);
            entity.Property(e => e.CredentialsNonExpired).HasDefaultValue(true);
            entity.Property(e => e.DataCriacao).HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.Username).IsUnique().HasDatabaseName("IX_Users_Username");
        });
    }
}
