using FoodApp.Models;

namespace FoodApp.Repositories
{
    public interface IRestaurantRepository
    {
        Task<List<Restaurant>> GetAllRestaurantsAsync();
        Task<List<MenuItem>> GetRestaurantMenuAsync(string restaurantCode);
        Task<List<Restaurant>> SearchRestaurantsByCuisineAsync(string cuisineName);
        Task<List<Restaurant>> GetVegRestaurantsAsync();
        Task<List<MenuItem>> GetItemsUnder300Async();
    }
}
