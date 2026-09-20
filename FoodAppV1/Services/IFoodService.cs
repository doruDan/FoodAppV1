using FoodAppV1.Models;
using System.Text.Json.Nodes;

namespace FoodAppV1.Services
{
    public interface IFoodService
    {
        Task<List<FoodModel>> GetFoodOptions(string foodname);

        Task<FoodModel> GetFoodDetails(int foodID);
    }
}
