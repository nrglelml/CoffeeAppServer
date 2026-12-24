namespace CoffeeApp.API.DTOs.BannerDtos
{
    public class UpdateBannerDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? SubTitle { get; set; }
        public string? BottomText { get; set; }
        public string ImageUrl { get; set; }
    }
}
