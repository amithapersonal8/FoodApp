using FoodApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodApp.Repositories
{
    public class RestaurantRepository : IRestaurantRepository
    {
        private readonly string _connectionString;

        public RestaurantRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<List<Restaurant>> GetAllRestaurantsAsync()
        {
            return await GetRestaurantsFromProcedureAsync("sp_GetAllRestaurants");
        }

        public async Task<List<Restaurant>> GetVegRestaurantsAsync()
        {
            return await GetRestaurantsFromProcedureAsync("sp_GetVegRestaurants");
        }

        public async Task<List<Restaurant>> SearchRestaurantsByCuisineAsync(string cuisineName)
        {
            var restaurants = new List<Restaurant>();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_SearchRestaurantsByCuisine", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CuisineName", cuisineName);

            await con.OpenAsync();
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                restaurants.Add(new Restaurant
                {
                    RestaurantCode = reader["RestaurantCode"].ToString(),
                    Name = reader["Name"].ToString(),
                    AreaName = reader["AreaName"].ToString(),
                    CostForTwo = reader["CostForTwo"].ToString(),
                    AvgRatingString = reader["AvgRatingString"].ToString(),
                    TotalRatingsString = reader["TotalRatingsString"].ToString(),
                    DeliveryTime = Convert.ToInt32(reader["DeliveryTime"]),
                    SlaString = reader["SlaString"].ToString()
                });
            }

            return restaurants;
        }

        public async Task<List<MenuItem>> GetRestaurantMenuAsync(string restaurantCode)
        {
            var menuItems = new List<MenuItem>();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_GetRestaurantMenuByRestaurantId", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RestaurantCode", restaurantCode);

            await con.OpenAsync();
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                menuItems.Add(MapMenuItem(reader));
            }

            return menuItems;
        }

        public async Task<List<MenuItem>> GetItemsUnder300Async()
        {
            var items = new List<MenuItem>();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_GetItemsUnder300", con);

            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                items.Add(MapMenuItem(reader));
            }

            return items;
        }

        private async Task<List<Restaurant>> GetRestaurantsFromProcedureAsync(string procedureName)
        {
            var restaurants = new List<Restaurant>();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new(procedureName, con);

            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                restaurants.Add(new Restaurant
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    RestaurantCode = reader["RestaurantCode"].ToString(),
                    Name = reader["Name"].ToString(),
                    CloudinaryImageId = reader["CloudinaryImageId"].ToString(),
                    Locality = reader["Locality"].ToString(),
                    AreaName = reader["AreaName"].ToString(),
                    CostForTwo = reader["CostForTwo"].ToString(),
                    AvgRating = Convert.ToDecimal(reader["AvgRating"]),
                    AvgRatingString = reader["AvgRatingString"].ToString(),
                    TotalRatingsString = reader["TotalRatingsString"].ToString(),
                    DeliveryTime = Convert.ToInt32(reader["DeliveryTime"]),
                    LastMileTravel = Convert.ToDecimal(reader["LastMileTravel"]),
                    SlaString = reader["SlaString"].ToString(),
                    Cuisines = reader["Cuisines"] == DBNull.Value ? null : reader["Cuisines"].ToString(),
                    IsVeg = reader["IsVeg"] != DBNull.Value
                    ? Convert.ToBoolean(reader["IsVeg"])
                    : false,
                });
            }

            return restaurants;
        }

        private MenuItem MapMenuItem(SqlDataReader reader)
        {
            return new MenuItem
            {
                RestaurantCode = reader["RestaurantCode"].ToString(),
                RestaurantName = reader["RestaurantName"].ToString(),
                CostForTwo = reader["CostForTwo"].ToString(),
                AvgRatingString = reader["AvgRatingString"].ToString(),
                MenuCategory = reader["MenuCategory"].ToString(),
                ItemCode = reader["ItemCode"].ToString(),
                ItemName = reader["ItemName"].ToString(),
                Description = reader["Description"].ToString(),
                ImageId = reader["ImageId"].ToString(),
                Price = Convert.ToInt32(reader["Price"]),
                PriceInRupees = Convert.ToDecimal(reader["PriceInRupees"]),
                DefaultPrice = reader["DefaultPrice"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(reader["DefaultPrice"]),
                IsVeg = Convert.ToBoolean(reader["IsVeg"])
            };
        }
    }
}
