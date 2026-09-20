using FoodAppV1.Services;
using FoodAppV1.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodAppV1.Controllers
{
    public class FoodController : Controller
    {
        private readonly ILogger<FoodController> _logger;
        private readonly IFoodService _foodService;

        public FoodController(ILogger<FoodController> logger, IFoodService foodService)
        {
            _logger = logger;
            _foodService = foodService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> AllFoodsOfType(string foodname)
        {
            var foodSearchResults = await _foodService.GetFoodOptions(foodname);

            List<AllFoodsOfTypeDTO> foodsList = foodSearchResults.Select(f => new AllFoodsOfTypeDTO
            {
                FdcId = f.FdcId,
                Description = f.Description,
            }).ToList();

            return View(foodsList);
        }

        [HttpGet]

        public async Task<IActionResult> ShowFoodNutrients(int id)
        {
            var nutritientsSearchResults = await _foodService.GetFoodDetails(id);
            return View(nutritientsSearchResults);
        }
    }
}
