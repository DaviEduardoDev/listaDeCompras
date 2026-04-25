using Microsoft.EntityFrameworkCore;
using ShoppingListApp.Data;
using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

/// <summary>
/// Implementação do serviço de CRUD para itens da lista de compras.
/// Todas as operações são escopadas a uma lista específica.
/// </summary>
public sealed class ShoppingService(AppDbContext context, ICategoryService categoryService) : IShoppingService
{
    public async Task<List<ShoppingItem>> GetItemsByListAsync(Guid listId, CancellationToken cancellationToken = default)
    {
        return await context.ShoppingItems
            .Where(item => item.ShoppingListId == listId)
            .OrderBy(item => item.IsPurchased)
            .ThenByDescending(item => item.Id)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<ShoppingItem?> GetItemByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.ShoppingItems
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
    }

    public async Task<ShoppingItem> AddItemAsync(Guid listId, ShoppingItem item, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        item.Id = Guid.CreateVersion7();
        item.ShoppingListId = listId;

        if (item.CategoryId == Guid.Empty)
        {
            item.CategoryId = await PredictCategoryAsync(item.Name, cancellationToken);
        }

        context.ShoppingItems.Add(item);
        await context.SaveChangesAsync(cancellationToken);

        return item;
    }

    public async Task<ShoppingItem> UpdateItemAsync(ShoppingItem item, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        var existing = await context.ShoppingItems
            .FindAsync([item.Id], cancellationToken)
            ?? throw new KeyNotFoundException($"Item com Id '{item.Id}' não encontrado.");

        existing.Name = item.Name;
        existing.Price = item.Price;
        existing.Quantity = item.Quantity;
        existing.IsPurchased = item.IsPurchased;
        existing.CategoryId = item.CategoryId;

        await context.SaveChangesAsync(cancellationToken);

        return existing;
    }

    public async Task<bool> DeleteItemAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var rowsDeleted = await context.ShoppingItems
            .Where(item => item.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsDeleted > 0;
    }

    public async Task<ShoppingItem> TogglePurchasedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await context.ShoppingItems
            .FindAsync([id], cancellationToken)
            ?? throw new KeyNotFoundException($"Item com Id '{id}' não encontrado.");

        item.IsPurchased = !item.IsPurchased;

        await context.SaveChangesAsync(cancellationToken);

        return item;
    }

    public async Task<int> DeleteAllByListAsync(Guid listId, CancellationToken cancellationToken = default)
    {
        return await context.ShoppingItems
            .Where(item => item.ShoppingListId == listId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<List<Category>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await context.Categories
            .OrderBy(c => c.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Guid> PredictCategoryAsync(string itemName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            return CategoryDefaults.Outros;

        var lowerName = itemName.ToLowerInvariant();

        var recentItem = await context.ShoppingItems
            .Where(i => i.Name.ToLower() == lowerName)
            .OrderByDescending(i => i.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (recentItem != null && recentItem.CategoryId != Guid.Empty)
        {
            return recentItem.CategoryId;
        }

        return categoryService.PredictCategoryId(itemName);
    }
}
