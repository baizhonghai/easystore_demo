using ECommerce.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class CategoryService
    {
        private readonly ECommerceDbContext _context;
        public CategoryService(ECommerceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<object>> GetCategoriesAsync()
        {
            var categories = await _context.Categories
                .Where(c => c.ParentId == null)
                .OrderBy(c => c.SortOrder)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    Children = _context.Categories
                        .Where(sub => sub.ParentId == c.Id)
                        .OrderBy(sub => sub.SortOrder)
                        .Select(sub => new { sub.Id, sub.Name })
                        .ToList()
                })
                .ToListAsync();

            return categories;
        }
    }
}
