using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

/// <summary>
/// Contrato para operações CRUD de listas de compras.
/// </summary>
public interface IShoppingListService
{
    Task<List<ShoppingList>> GetAllListsAsync(CancellationToken cancellationToken = default);
    Task<List<ShoppingList>> GetListsPagedAsync(int skip, int take, CancellationToken cancellationToken = default);

    Task<ShoppingList?> GetListByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ShoppingList> CreateListAsync(string supermarketName, CancellationToken cancellationToken = default);

    Task<ShoppingList> UpdateListAsync(Guid id, string supermarketName, CancellationToken cancellationToken = default);

    Task<ShoppingList> SaveCompleteListAsync(string supermarketName, DateTime date, List<ShoppingItem> items, CancellationToken cancellationToken = default);

    Task<bool> DeleteListAsync(Guid id, CancellationToken cancellationToken = default);
}
