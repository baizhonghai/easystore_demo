using ECommerce.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class BannerService
    {
        private readonly ECommerceDbContext _context;
        public BannerService(ECommerceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<object>> GetBannersAsync(string position = "home")
        {
            var banners = await _context.Banners
                .Where(b => b.Position == position && b.IsActive)
                .OrderBy(b => b.SortOrder)
                .Select(b => new
                {
                    b.Id,
                    b.ImageUrl,
                    b.Link
                })
                .ToListAsync();

            return banners;
        }
    }
}
