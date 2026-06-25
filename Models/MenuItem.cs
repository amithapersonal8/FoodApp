namespace FoodApp.Models
{
    public class MenuItem
    {
        public string? RestaurantCode { get; set; }
        public string? RestaurantName { get; set; }
        public string? CostForTwo { get; set; }
        public string? AvgRatingString { get; set; }
        public string? MenuCategory { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? Description { get; set; }
        public string? ImageId { get; set; }
        public int Price { get; set; }
        public decimal PriceInRupees { get; set; }
        public int? DefaultPrice { get; set; }
        public bool IsVeg { get; set; }
    }
}
