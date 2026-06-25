using FoodApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController: ControllerBase
    {
        private readonly IRestaurantService _service;

        public RestaurantsController(IRestaurantService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRestaurants()
        {
            var result = await _service.GetAllRestaurantsAsync();
            return Ok(result);
        }

        [HttpGet("{restaurantCode}/menu")]
        public async Task<IActionResult> GetRestaurantMenu(string restaurantCode)
        {
            var result = await _service.GetRestaurantMenuAsync(restaurantCode);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchByCuisine([FromQuery] string cuisine)
        {
            var result = await _service.SearchRestaurantsByCuisineAsync(cuisine);
            return Ok(result);
        }

        [HttpGet("veg")]
        public async Task<IActionResult> GetVegRestaurants()
        {
            var result = await _service.GetVegRestaurantsAsync();
            return Ok(result);
        }

        [HttpGet("items-under-300")]
        public async Task<IActionResult> GetItemsUnder300()
        {
            var result = await _service.GetItemsUnder300Async();
            return Ok(result);
        }
    }
}
