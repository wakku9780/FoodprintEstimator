using FoodprintEstimator.Models;
using FoodprintEstimator.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodprintEstimator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstimateController : ControllerBase
    {
        private readonly IngredientService _ingredientService;
        private readonly CarbonService _carbonService;
        private readonly VisionService _visionService;

        // Constructor injection (DI)
        public EstimateController(
            IngredientService ingredientService,
            CarbonService carbonService,
            VisionService visionService)
        {
            _ingredientService = ingredientService;
            _carbonService = carbonService;
            _visionService = visionService;
        }

        [HttpPost("estimate")]
        public async Task<ActionResult<EstimateResponse>> EstimateDish([FromBody] EstimateRequest request)
        {
            var ingredients = await _ingredientService.GetIngredientsAsync(request.Dish);
            var carbonList = _carbonService.CalculateCarbon(ingredients);

            return new EstimateResponse
            {
                Dish = request.Dish,
                Ingredients = carbonList,
                EstimatedCarbonKg = carbonList.Sum(x => x.CarbonKg)
            };
        }

        [HttpPost("estimate/image")]
        public async Task<ActionResult<EstimateResponse>> EstimateFromImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No image uploaded");

            var filePath = Path.GetTempFileName();
            using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            var dishName = await _visionService.IdentifyDishFromImageAsync(filePath);
            var ingredients = await _ingredientService.GetIngredientsAsync(dishName);
            var carbonList = _carbonService.CalculateCarbon(ingredients);

            return new EstimateResponse
            {
                Dish = dishName,
                Ingredients = carbonList,
                EstimatedCarbonKg = carbonList.Sum(x => x.CarbonKg)
            };
        }
    }
}
