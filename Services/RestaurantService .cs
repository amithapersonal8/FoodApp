using FoodApp.Models;
using FoodApp.Repositories;

namespace FoodApp.Services
{
    public class RestaurantService: IRestaurantService
    {
        private readonly IRestaurantRepository _repository;

        public RestaurantService(IRestaurantRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponse<List<Restaurant>>> GetAllRestaurantsAsync()
        {
            var data = await _repository.GetAllRestaurantsAsync();

            return new ApiResponse<List<Restaurant>>
            {
                Success = true,
                Message = "Restaurant list fetched successfully",
                Data = data
            };
        }

        public async Task<ApiResponse<List<MenuItem>>> GetRestaurantMenuAsync(string restaurantCode)
        {
            if (string.IsNullOrWhiteSpace(restaurantCode))
            {
                return new ApiResponse<List<MenuItem>>
                {
                    Success = false,
                    Message = "Restaurant code is required"
                };
            }

            var data = await _repository.GetRestaurantMenuAsync(restaurantCode);

            return new ApiResponse<List<MenuItem>>
            {
                Success = data.Any(),
                Message = data.Any()
                    ? "Restaurant menu fetched successfully"
                    : "Restaurant menu not found",
                Data = data
            };
        }

        public async Task<ApiResponse<List<Restaurant>>> SearchRestaurantsByCuisineAsync(string cuisineName)
        {
            var data = await _repository.SearchRestaurantsByCuisineAsync(cuisineName);

            return new ApiResponse<List<Restaurant>>
            {
                Success = true,
                Message = "Restaurants fetched successfully",
                Data = data
            };
        }

        public async Task<ApiResponse<List<Restaurant>>> GetVegRestaurantsAsync()
        {
            var data = await _repository.GetVegRestaurantsAsync();

            return new ApiResponse<List<Restaurant>>
            {
                Success = true,
                Message = "Veg restaurants fetched successfully",
                Data = data
            };
        }

        public async Task<ApiResponse<List<MenuItem>>> GetItemsUnder300Async()
        {
            var data = await _repository.GetItemsUnder300Async();

            return new ApiResponse<List<MenuItem>>
            {
                Success = true,
                Message = "Items under ₹300 fetched successfully",
                Data = data
            };
        }
    }
}
