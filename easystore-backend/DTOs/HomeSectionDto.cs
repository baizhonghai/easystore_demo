namespace ECommerce.DTOs.Home
{
    public class HomeSectionDto
    {
        public string Title { get; set; } = string.Empty;
        public IEnumerable<ProductSummaryDto> Products { get; set; } = Enumerable.Empty<ProductSummaryDto>();
    }
}