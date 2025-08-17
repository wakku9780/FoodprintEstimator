using FoodprintEstimator.Models;

namespace FoodprintEstimator.Services
{
    public class CarbonService
    {
        private readonly Dictionary<string, double> _carbonValues = new()
        {
            { "Rice", 1.1 },
            { "Chicken", 2.5 },
            { "Spices", 0.2 },
            { "Oil", 0.4 },
            { "Cheese", 2.0 },
            { "Tomato", 0.3 },
            { "Dough", 0.8 }
        };

        public List<IngredientCarbon> CalculateCarbon(List<string> ingredients)
        {
            var list = new List<IngredientCarbon>();
            foreach (var ingredient in ingredients)
            {
                _carbonValues.TryGetValue(ingredient, out double carbon);
                list.Add(new IngredientCarbon { Name = ingredient, CarbonKg = carbon });
            }
            return list;
        }
    }
}
