namespace FoodApp.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string? RestaurantCode { get; set; }
        public string? Name { get; set; }
        public string? CloudinaryImageId { get; set; }
        public string? Locality { get; set; }
        public string? AreaName { get; set; }
        public string? CostForTwo { get; set; }
        public decimal AvgRating { get; set; }
        public string? AvgRatingString { get; set; }
        public string? TotalRatingsString { get; set; }
        public bool IsVeg { get; set; }
        public int DeliveryTime { get; set; }
        public decimal LastMileTravel { get; set; }
        public string? SlaString { get; set; }
        public string? Cuisines { get; set; }
    }
}
