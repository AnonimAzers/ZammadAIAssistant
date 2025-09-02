using System.Text.Json;

namespace Infrastructure.Helpers
{
    public static class OpenAICreateBody
    {
        public static string CreateOpenAIBody(string Model, string Message, bool Stream = false, string Prompt = "") 
            => JsonSerializer.Serialize(new { 
                model = Model,
                stream = Stream,
                messages = new[]
                {
                    new {role = "system", content = Prompt},
                    new {role = "user", content = Message}
                }
            });

    }
}
