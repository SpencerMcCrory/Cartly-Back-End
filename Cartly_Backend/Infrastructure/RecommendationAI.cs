using Cartly_Backend.Infrastructure.Interfaces;
using Newtonsoft.Json;
using System.Text;
using Cartly_Backend.Infrastructure.MSSQL.Models;
using Cartly_Backend.Infrastructure.MSSQL.Queries;
using System.Xml;
using Formatting = Newtonsoft.Json.Formatting;
using Cartly_Backend.Infrastructure.Gemini;
using Microsoft.Extensions.Options;

namespace Cartly_Backend.Infrastructure
{
    public class RecommendationAI : IRecommendationAI
    {
        private readonly HttpClient _httpClient;
        private readonly ProductQueries _productQueries;
        private readonly string _apiKey;

        public RecommendationAI(HttpClient httpClient, ProductQueries productQueries, IOptions<GeminiConfig> geminiConfig)
        {
            _httpClient = httpClient;
            _productQueries = productQueries;
            _apiKey = geminiConfig.Value.ApiKey;
        }

        public async Task<object> GetRecommendationAsync(string userInput)
        {
            var products = await _productQueries.GetAllProducts();

            var productSummaries = products.Select(p => new
            {
                p.ProductID,
                p.Name,
                p.Description,
                p.Price
            });

            string contextJson = JsonConvert.SerializeObject(productSummaries, Formatting.Indented);

            var prompt = $@"You are a smart shopping assistant. The user said: '{userInput}'. 
                         Here is our product catalog:
                        {contextJson}

                        Pick the best product for the user. Return ONLY valid JSON in this format:
                        {{
                            ""productId"": """",
                            ""name"": """",
                            ""reason"": """"}}";

            var payload = new
            {
                model = "models/gemini-2.0-flash",
                contents = new[]
                {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={_apiKey}")
            {
                Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json")
            };

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Gemini API error: {content}");

            dynamic result = JsonConvert.DeserializeObject(content);
            string rawText = result?.candidates[0]?.content?.parts[0]?.text?.ToString();

            string cleanedJson = rawText.Replace("```json", "").Replace("```", "").Trim();

            var json = JsonConvert.DeserializeObject<RecommendationResponse>(cleanedJson);
            return json;
        }
    }
}
