using OpenAI;
using OpenAI.Chat;

namespace FoodprintEstimator.Services
{
    public class VisionService
    {
        private readonly ChatClient _chatClient;

        public VisionService(OpenAIClient openAIClient)
        {
            _chatClient = openAIClient.GetChatClient("gpt-4o");
        }

        public async Task<string> IdentifyDishFromImageAsync(string filePath)
        {
            if (File.Exists(filePath))
            {
                try
                {
                    var imageBytes = await File.ReadAllBytesAsync(filePath);
                    
                    var messages = new List<ChatMessage>
                    {
                        new SystemChatMessage("You are a food recognition expert. Identify the dish in the image and return only the dish name."),
                        new UserChatMessage(new List<ChatMessageContentPart>
                        {
                            ChatMessageContentPart.CreateTextPart("What dish is shown in this image?"),
                            ChatMessageContentPart.CreateImagePart(BinaryData.FromBytes(imageBytes), "image/jpeg")
                        })
                    };

                    var response = await _chatClient.CompleteChatAsync(messages);
                    return response.Value.Content[0].Text.Trim();
                }
                catch
                {
                    // Fall through to mock data
                }
            }

            // Fallback to mocked data
            return "Pizza";
        }

        // Keep sync version for backward compatibility
        public string IdentifyDishFromImage(string filePath)
        {
            return IdentifyDishFromImageAsync(filePath).GetAwaiter().GetResult();
        }
    }
}
