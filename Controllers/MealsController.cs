using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace MealDbApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MealsController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public MealsController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new { message = "Meal API is working" });
        }

        /// <summary>
        /// Returns the meal with the least number of ingredients
        /// </summary>
        /// <param name="mealName">Name of the meal to search</param>
        [HttpGet("least-ingredients")]
        public async Task<IActionResult> GetMealWithLeastIngredients([FromQuery] string mealName)
        {
            if (string.IsNullOrWhiteSpace(mealName))
            {
                return BadRequest(new
                {
                    message = "Meal name is required"
                });
            }

            try
            {
                var response = await _httpClient.GetAsync(
                    $"https://www.themealdb.com/api/json/v1/1/search.php?s={mealName}"
                );

                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                var mealResponse = System.Text.Json.JsonSerializer.Deserialize<MealDbResponse>(
                    content,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

                if (mealResponse?.Meals == null || mealResponse.Meals.Count == 0)
                {
                    return NotFound(new
                    {
                        message = "Meal not found. Please check the meal name."
                    });
                }

                MealInfo? mealWithLeastIngredients = null;
                int minIngredientCount = int.MaxValue;

                foreach (var meal in mealResponse.Meals)
                {
                    var ingredients = new List<string>();

                    for (int i = 1; i <= 20; i++)
                    {
                        var property = typeof(MealData).GetProperty($"strIngredient{i}");
                        var ingredient = property?.GetValue(meal) as string;

                        if (!string.IsNullOrWhiteSpace(ingredient))
                        {
                            ingredients.Add(ingredient);
                        }
                    }

                    if (ingredients.Count < minIngredientCount)
                    {
                        minIngredientCount = ingredients.Count;
                        mealWithLeastIngredients = new MealInfo
                        {
                            MealName       = meal.strMeal ?? "Unknown",
                            IngredientCount = ingredients.Count,
                            Ingredients     = ingredients,

                            // NEW FIELDS
                            Thumbnail    = meal.strMealThumb,
                            Instructions = meal.strInstructions,
                            Category     = meal.strCategory,
                            Area         = meal.strArea
                        };
                    }
                }

                return Ok(mealWithLeastIngredients);
            }
            catch (HttpRequestException)
            {
                return StatusCode(500, new
                {
                    message = "Error calling TheMealDB external API"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred"
                });
            }
        }
    }

    // ===== MODELS =====

    public class MealDbResponse
    {
        [JsonPropertyName("meals")]
        public List<MealData>? Meals { get; set; }
    }

    public class MealData
    {
        [JsonPropertyName("idMeal")]
        public string? IdMeal { get; set; }

        [JsonPropertyName("strMeal")]
        public string? strMeal { get; set; }

        [JsonPropertyName("strMealThumb")]
        public string? strMealThumb { get; set; }

        [JsonPropertyName("strInstructions")]
        public string? strInstructions { get; set; }

        [JsonPropertyName("strCategory")]
        public string? strCategory { get; set; }

        [JsonPropertyName("strArea")]
        public string? strArea { get; set; }

        [JsonPropertyName("strIngredient1")]  public string? strIngredient1  { get; set; }
        [JsonPropertyName("strIngredient2")]  public string? strIngredient2  { get; set; }
        [JsonPropertyName("strIngredient3")]  public string? strIngredient3  { get; set; }
        [JsonPropertyName("strIngredient4")]  public string? strIngredient4  { get; set; }
        [JsonPropertyName("strIngredient5")]  public string? strIngredient5  { get; set; }
        [JsonPropertyName("strIngredient6")]  public string? strIngredient6  { get; set; }
        [JsonPropertyName("strIngredient7")]  public string? strIngredient7  { get; set; }
        [JsonPropertyName("strIngredient8")]  public string? strIngredient8  { get; set; }
        [JsonPropertyName("strIngredient9")]  public string? strIngredient9  { get; set; }
        [JsonPropertyName("strIngredient10")] public string? strIngredient10 { get; set; }
        [JsonPropertyName("strIngredient11")] public string? strIngredient11 { get; set; }
        [JsonPropertyName("strIngredient12")] public string? strIngredient12 { get; set; }
        [JsonPropertyName("strIngredient13")] public string? strIngredient13 { get; set; }
        [JsonPropertyName("strIngredient14")] public string? strIngredient14 { get; set; }
        [JsonPropertyName("strIngredient15")] public string? strIngredient15 { get; set; }
        [JsonPropertyName("strIngredient16")] public string? strIngredient16 { get; set; }
        [JsonPropertyName("strIngredient17")] public string? strIngredient17 { get; set; }
        [JsonPropertyName("strIngredient18")] public string? strIngredient18 { get; set; }
        [JsonPropertyName("strIngredient19")] public string? strIngredient19 { get; set; }
        [JsonPropertyName("strIngredient20")] public string? strIngredient20 { get; set; }
    }

    public class MealInfo
    {
        public string MealName { get; set; } = string.Empty;
        public int    IngredientCount { get; set; }
        public List<string> Ingredients { get; set; } = new();

        // NEW PROPERTIES
        public string? Thumbnail { get; set; }
        public string? Instructions { get; set; }
        public string? Category { get; set; }
        public string? Area { get; set; }
    }
}
