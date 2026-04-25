using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

/// <summary>
/// Contrato para operações CRUD de itens dentro de uma lista de compras.
/// Todas as operações são escopadas a uma lista específica via listId.
/// </summary>
public interface IShoppingService
{
    Task<List<ShoppingItem>> GetItemsByListAsync(Guid listId, CancellationToken cancellationToken = default);

    Task<ShoppingItem?> GetItemByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ShoppingItem> AddItemAsync(Guid listId, ShoppingItem item, CancellationToken cancellationToken = default);

    Task<ShoppingItem> UpdateItemAsync(ShoppingItem item, CancellationToken cancellationToken = default);

    Task<bool> DeleteItemAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ShoppingItem> TogglePurchasedAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> DeleteAllByListAsync(Guid listId, CancellationToken cancellationToken = default);

    Task<List<Category>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);

    Task<Guid> PredictCategoryAsync(string itemName, CancellationToken cancellationToken = default);
}
