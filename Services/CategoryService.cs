using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public sealed class CategoryService : ICategoryService
{
    private readonly Dictionary<string, Guid> _keywordMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // Açougue
        { "carne", CategoryDefaults.Acougue },
        { "frango", CategoryDefaults.Acougue },
        { "bife", CategoryDefaults.Acougue },
        { "linguica", CategoryDefaults.Acougue },
        { "linguiça", CategoryDefaults.Acougue },
        { "peixe", CategoryDefaults.Acougue },
        { "salsicha", CategoryDefaults.Acougue },
        
        // Hortifrúti
        { "maca", CategoryDefaults.Hortifruti },
        { "maçã", CategoryDefaults.Hortifruti },
        { "banana", CategoryDefaults.Hortifruti },
        { "alface", CategoryDefaults.Hortifruti },
        { "tomate", CategoryDefaults.Hortifruti },
        { "cebola", CategoryDefaults.Hortifruti },
        { "alho", CategoryDefaults.Hortifruti },
        { "batata", CategoryDefaults.Hortifruti },
        { "cenoura", CategoryDefaults.Hortifruti },
        { "limao", CategoryDefaults.Hortifruti },
        { "limão", CategoryDefaults.Hortifruti },
        { "uva", CategoryDefaults.Hortifruti },
        { "frutas", CategoryDefaults.Hortifruti },
        { "hortaliças", CategoryDefaults.Hortifruti },
        { "hortifruti", CategoryDefaults.Hortifruti },
        { "hortifrúti", CategoryDefaults.Hortifruti },
        { "fruta", CategoryDefaults.Hortifruti },


        // Limpeza
        { "sabao", CategoryDefaults.Limpeza },
        { "sabão", CategoryDefaults.Limpeza },
        { "detergente", CategoryDefaults.Limpeza },
        { "amaciante", CategoryDefaults.Limpeza },
        { "desinfetante", CategoryDefaults.Limpeza },
        { "esponja", CategoryDefaults.Limpeza },
        { "agua sanitaria", CategoryDefaults.Limpeza },
        { "água sanitária", CategoryDefaults.Limpeza },
        { "papel higienico", CategoryDefaults.Limpeza },
        { "papel higiênico", CategoryDefaults.Limpeza },
        { "lixo", CategoryDefaults.Limpeza },
        { "limpador", CategoryDefaults.Limpeza },
        { "alvejante", CategoryDefaults.Limpeza },
        { "limpeza", CategoryDefaults.Limpeza },
        { "saco de lixo", CategoryDefaults.Limpeza },


        // Padaria
        { "pao", CategoryDefaults.Padaria },
        { "pão", CategoryDefaults.Padaria },
        { "bolo", CategoryDefaults.Padaria },
        { "torta", CategoryDefaults.Padaria },
        { "salgado", CategoryDefaults.Padaria },
        { "biscoito", CategoryDefaults.Padaria },
        { "bolacha", CategoryDefaults.Padaria },

        // Bebidas
        { "refrigerante", CategoryDefaults.Bebidas },
        { "suco", CategoryDefaults.Bebidas },
        { "agua", CategoryDefaults.Bebidas },
        { "água", CategoryDefaults.Bebidas },
        { "cerveja", CategoryDefaults.Bebidas },
        { "vinho", CategoryDefaults.Bebidas },
        { "cafe", CategoryDefaults.Bebidas },
        { "café", CategoryDefaults.Bebidas },

        // Laticínios
        { "leite", CategoryDefaults.Laticinios },
        { "queijo", CategoryDefaults.Laticinios },
        { "manteiga", CategoryDefaults.Laticinios },
        { "iogurte", CategoryDefaults.Laticinios },
        { "requeijao", CategoryDefaults.Laticinios },
        { "requeijão", CategoryDefaults.Laticinios }
    };

    public Guid PredictCategoryId(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            return CategoryDefaults.Outros;

        var normalizedName = itemName.ToLowerInvariant();

        foreach (var kvp in _keywordMap)
        {
            if (normalizedName.Contains(kvp.Key))
            {
                return kvp.Value;
            }
        }

        return CategoryDefaults.Outros;
    }
}
