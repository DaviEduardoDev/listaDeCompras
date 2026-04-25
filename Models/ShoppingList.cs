namespace ShoppingListApp.Models;

/// <summary>
/// Representa uma lista de compras associada a um supermercado.
/// Contém uma coleção de itens com relacionamento 1:N (Cascade Delete).
/// </summary>
public sealed class ShoppingList
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public required string SupermarketName { get; set; }

    public ICollection<ShoppingItem> Items { get; set; } = [];
}
