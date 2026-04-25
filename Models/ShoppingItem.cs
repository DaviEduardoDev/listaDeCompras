namespace ShoppingListApp.Models;

/// <summary>
/// Representa um item da lista de compras.
/// Pertence a uma ShoppingList via Foreign Key.
/// </summary>
public sealed class ShoppingItem
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public required string Name { get; set; }

    public decimal Price { get; set; }

    public int Quantity { get; set; } = 1;

    public bool IsPurchased { get; set; }

    // ── Foreign Key ──────────────────────────────────────────────────────
    public Guid ShoppingListId { get; set; }

    public ShoppingList? ShoppingList { get; set; }

    // ── Category FK ──────────────────────────────────────────────────────
    public Guid CategoryId { get; set; }

    public Category? Category { get; set; }
}
