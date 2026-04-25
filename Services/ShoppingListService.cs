using Microsoft.EntityFrameworkCore;
using ShoppingListApp.Data;
using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

/// <summary>
/// Implementação do serviço de CRUD para listas de compras.
/// Ao deletar uma lista, o Cascade Delete do EF Core remove todos os itens associados.
/// </summary>
public sealed class ShoppingListService(AppDbContext context) : IShoppingListService
{
    public async Task<List<ShoppingList>> GetAllListsAsync(CancellationToken cancellationToken = default)
    {
        return await context.ShoppingLists
            .Include(l => l.Items)
            .OrderByDescending(l => l.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ShoppingList>> GetListsPagedAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        return await context.ShoppingLists
            .Include(l => l.Items)
            .OrderByDescending(l => l.CreatedAt)
            .Skip(skip)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<ShoppingList?> GetListByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.ShoppingLists
            .Include(l => l.Items.OrderBy(i => i.IsPurchased).ThenByDescending(i => i.Id))
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<ShoppingList> CreateListAsync(string supermarketName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(supermarketName);

        var list = new ShoppingList
        {
            Id = Guid.CreateVersion7(),
            SupermarketName = supermarketName,
            CreatedAt = DateTime.UtcNow
        };

        context.ShoppingLists.Add(list);
        await context.SaveChangesAsync(cancellationToken);

        return list;
    }

    public async Task<ShoppingList> UpdateListAsync(Guid id, string supermarketName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(supermarketName);

        var existing = await context.ShoppingLists
            .FindAsync([id], cancellationToken)
            ?? throw new KeyNotFoundException($"Lista com Id '{id}' não encontrada.");

        existing.SupermarketName = supermarketName;
        await context.SaveChangesAsync(cancellationToken);

        return existing;
    }

    public async Task<ShoppingList> SaveCompleteListAsync(string supermarketName, DateTime date, List<ShoppingItem> items, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(supermarketName);
        ArgumentNullException.ThrowIfNull(items);

        var listId = Guid.CreateVersion7();
        
        var list = new ShoppingList
        {
            Id = listId,
            SupermarketName = supermarketName,
            CreatedAt = date,
            Items = items
        };

        foreach (var item in items)
        {
            item.Id = Guid.CreateVersion7();
            item.ShoppingListId = listId;
        }

        context.ShoppingLists.Add(list);
        await context.SaveChangesAsync(cancellationToken);

        return list;
    }

    public async Task<bool> DeleteListAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var list = await context.ShoppingLists
            .FindAsync([id], cancellationToken);

        if (list is null) return false;

        // Cascade Delete: EF Core remove automaticamente todos os ShoppingItems
        context.ShoppingLists.Remove(list);
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
