using Microsoft.EntityFrameworkCore;
using ShoppingListApp.Models;

namespace ShoppingListApp.Data;

/// <summary>
/// Contexto do banco de dados da aplicação.
/// Gerencia a conexão e o mapeamento das entidades para o SQLite.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ShoppingList> ShoppingLists => Set<ShoppingList>();
    public DbSet<ShoppingItem> ShoppingItems => Set<ShoppingItem>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── ShoppingList ─────────────────────────────────────────────────
        modelBuilder.Entity<ShoppingList>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.SupermarketName)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(e => e.CreatedAt)
                  .IsRequired();

            // 1:N → Cascade Delete: ao deletar a lista, remove todos os itens
            entity.HasMany(e => e.Items)
                  .WithOne(i => i.ShoppingList)
                  .HasForeignKey(i => i.ShoppingListId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ── ShoppingItem ─────────────────────────────────────────────────
        modelBuilder.Entity<ShoppingItem>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(e => e.Price)
                  .HasColumnType("decimal(18,2)");

            // N:1 → Categoria (Restrito: não deletar categoria se houver item)
            entity.HasOne(e => e.Category)
                  .WithMany()
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Category ─────────────────────────────────────────────────────
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            // Data Seeding
            entity.HasData(
                new Category { Id = CategoryDefaults.Acougue, Name = "Açougue" },
                new Category { Id = CategoryDefaults.Hortifruti, Name = "Hortifrúti" },
                new Category { Id = CategoryDefaults.Limpeza, Name = "Limpeza" },
                new Category { Id = CategoryDefaults.Padaria, Name = "Padaria" },
                new Category { Id = CategoryDefaults.Bebidas, Name = "Bebidas" },
                new Category { Id = CategoryDefaults.Laticinios, Name = "Laticínios" },
                new Category { Id = CategoryDefaults.Outros, Name = "Outros" }
            );
        });
    }
}
