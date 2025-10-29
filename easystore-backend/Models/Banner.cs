namespace ECommerce.Models
{
    public class Banner
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string Position { get; set; } = "home";
        public int SortOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }
}
