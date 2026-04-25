namespace ShoppingListApp.Models;

/// <summary>
/// Representa uma categoria de produtos.
/// </summary>
public sealed class Category
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public required string Name { get; set; }
}

public static class CategoryDefaults
{
    public static readonly Guid Acougue = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid Hortifruti = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid Limpeza = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid Padaria = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid Bebidas = Guid.Parse("55555555-5555-5555-5555-555555555555");
    public static readonly Guid Laticinios = Guid.Parse("66666666-6666-6666-6666-666666666666");
    public static readonly Guid Outros = Guid.Parse("77777777-7777-7777-7777-777777777777");
}
