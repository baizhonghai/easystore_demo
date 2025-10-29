using Microsoft.AspNetCore.Mvc;
using ECommerce.Services;
using ECommerce.Filters;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/banners")]
    [ServiceFilter(typeof(LogActionParametersAttribute))]
    public class BannersController : ControllerBase
    {
        private readonly BannerService _service;

        public BannersController(BannerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetBanners([FromQuery] string position = "home")
        {
            var result = await _service.GetBannersAsync(position);
            return Ok(result);
        }
    }
}
