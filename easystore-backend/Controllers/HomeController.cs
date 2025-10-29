using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Filters;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/home")]
    [ServiceFilter(typeof(LogActionParametersAttribute))]
    public class HomeController : ControllerBase
    {
        private readonly HomeService _homeService;

        public HomeController(HomeService homeService)
        {
            _homeService = homeService;
        }

        [HttpGet("recommendations")]
        public async Task<IActionResult> GetRecommendations()
        {
            var sections = await _homeService.GetHomeRecommendationsAsync();
            return Ok(sections);
        }
    }
}