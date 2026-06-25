using FoodApp.Models;

namespace FoodApp.Services
{
    public interface IRestaurantService
    {
        Task<ApiResponse<List<Restaurant>>> GetAllRestaurantsAsync();
        Task<ApiResponse<List<MenuItem>>> GetRestaurantMenuAsync(string restaurantCode);
        Task<ApiResponse<List<Restaurant>>> SearchRestaurantsByCuisineAsync(string cuisineName);
        Task<ApiResponse<List<Restaurant>>> GetVegRestaurantsAsync();
        Task<ApiResponse<List<MenuItem>>> GetItemsUnder300Async();
    }
}
