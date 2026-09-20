using FoodAppV1.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FoodAppV1.Services
{
    public class FoodService : IFoodService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IConfiguration _config;

        public FoodService(IHttpClientFactory clientFactory, IConfiguration config)
        {
            _clientFactory = clientFactory;
            _config = config;
        }

        public async Task<List<FoodModel>> GetFoodOptions(string foodname)
        {
            var client = _clientFactory.CreateClient("meta");
            var APIKey = _config.GetValue<string>("APIKey");

            string requestUrl = client.BaseAddress.ToString() + "foods/search?api_key=" + APIKey + "&query=" + Uri.EscapeDataString(foodname);

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                JsonNode rootNode = await client.GetFromJsonAsync<JsonNode>(requestUrl);
                var foodsArrayNode = rootNode["foods"];
                List<FoodModel> foods = foodsArrayNode.Deserialize<List<FoodModel>>(options);
                return foods;
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"[FoodService Error] {ex.GetType().Name}: {ex.Message}");
                return null;
            }
        }
        public async Task<FoodModel> GetFoodDetails(int id)
        {
            var client = _clientFactory.CreateClient("meta");
            var APIKey = _config.GetValue<string>("APIKey");

            string requestUrl = client.BaseAddress.ToString() + "food/" + id + "?api_key=" + APIKey;

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                
                FoodModel searchResult = await client.GetFromJsonAsync<FoodModel>(requestUrl);
                return searchResult;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FoodService Error] {ex.GetType().Name}: {ex.Message}");
                return null;
            }
        }
    }
}
