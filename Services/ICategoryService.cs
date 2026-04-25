namespace ShoppingListApp.Services;

public interface ICategoryService
{
    Guid PredictCategoryId(string itemName);
}
