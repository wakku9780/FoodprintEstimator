using OpenAI;
using OpenAI.Chat;

namespace FoodprintEstimator.Services
{
    public class IngredientService
    {
        private readonly ChatClient _chatClient;

        public IngredientService(OpenAIClient openAIClient)
        {
            _chatClient = openAIClient.GetChatClient("gpt-4o-mini");
        }

        public async Task<List<string>> GetIngredientsAsync(string dishName)
        {
            try
            {
                var messages = new List<ChatMessage>
                {
                    new SystemChatMessage("You are a food expert. Given a dish name, return only the main ingredients as a comma-separated list."),
                    new UserChatMessage($"What are the main ingredients in {dishName}?")
                };

                var response = await _chatClient.CompleteChatAsync(messages);
                var ingredients = response.Value.Content[0].Text
                    .Split(',')
                    .Select(i => i.Trim())
                    .ToList();

                return ingredients;
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                Console.WriteLine($"OpenAI API Error: {ex.Message}");
                // Fall through to mocked data
            }

            // Fallback to mocked data if API is not configured or fails
            return dishName.ToLower() switch
            {
                "chicken biryani" => new List<string> { "Rice", "Chicken", "Spices", "Oil" },
                "pizza" => new List<string> { "Cheese", "Tomato", "Dough" },
                _ => new List<string> { "Unknown Ingredient" }
            };
        }

        // Keep the sync version for backward compatibility
        public List<string> GetIngredients(string dishName)
        {
            return GetIngredientsAsync(dishName).GetAwaiter().GetResult();
        }
    }
}
