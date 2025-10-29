using Microsoft.AspNetCore.Mvc;
using ECommerce.Services;
using ECommerce.Filters;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/categories")]
    [ServiceFilter(typeof(LogActionParametersAttribute))]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryService _service;

        public CategoriesController(CategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var result = await _service.GetCategoriesAsync();
            return Ok(result);
        }
    }
}
