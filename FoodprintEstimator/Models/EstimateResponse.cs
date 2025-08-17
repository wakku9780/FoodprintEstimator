namespace FoodprintEstimator.Models
{
    public class EstimateResponse
    {

        public string Dish { get; set; } = string.Empty;
        public double EstimatedCarbonKg { get; set; }
        public List<IngredientCarbon> Ingredients { get; set; } = new();
    }
}
