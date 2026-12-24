namespace CoffeeApp.API.DTOs.OfferDtos
{
    public class CreateOfferDto
    {
        public string Type { get; set; }
        public string DiscountText { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? Feature1 { get; set; }
        public string? Feature2 { get; set; }
        public string? Feature3 { get; set; }
    }
}
