using ECommerce.Data;
using ECommerce.DTOs.Home;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class HomeService
    {
        private readonly ECommerceDbContext _context;

        public HomeService(ECommerceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<HomeSectionDto>> GetHomeRecommendationsAsync()
        {
            var sections = new List<HomeSectionDto>();

            // 1. 新品上市模块 (取最新创建的8个商品)
            var newArrivals = await _context.Products
                .OrderByDescending(p => p.Id) // 假设 Id 越大越新
                .Take(8)
                .Select(p => new ProductSummaryDto { Id = p.Id, Name = p.Name, Price = p.Price, ImageUrl = p.ImageUrl })
                .ToListAsync();

            sections.Add(new HomeSectionDto { Title = "New Arrivals", Products = newArrivals });

            // 2. 热销商品模块 (目前没有销量数据，我们先随机取8个作为示例)
            var bestSellers = await _context.Products
                .OrderBy(p => Guid.NewGuid()) // 随机排序
                .Take(8)
                .Select(p => new ProductSummaryDto { Id = p.Id, Name = p.Name, Price = p.Price, ImageUrl = p.ImageUrl })
                .ToListAsync();

            sections.Add(new HomeSectionDto { Title = "Best Sellers", Products = bestSellers });

            // 3. 分类精选模块 (例如，选择 CategoryId 为 11 和 12 的分类)
            var featuredCategoryIds = new[] { 11, 12 }; // 假设我们推荐这两个分类
            foreach (var categoryId in featuredCategoryIds)
            {
                var category = await _context.Categories.FindAsync(categoryId);
                if (category != null)
                {
                    var categoryProducts = await _context.Products
                        .Where(p => p.CategoryId == categoryId)
                        .Take(8)
                        .Select(p => new ProductSummaryDto { Id = p.Id, Name = p.Name, Price = p.Price, ImageUrl = p.ImageUrl })
                        .ToListAsync();

                    sections.Add(new HomeSectionDto { Title = category.Name, Products = categoryProducts });
                }
            }

            return sections;
        }
    }
}