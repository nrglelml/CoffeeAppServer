namespace CoffeeApp.API.DTOs.AboutDtos
{
    public class ResultAboutDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? StoryTitle { get; set; }
        public string? StorySubTitle { get; set; }
        public string? StoryText { get; set; }
        public string? VisionTitle { get; set; }
        public string? VisionText { get; set; }
        public string? Feature1 { get; set; }
        public string? Feature2 { get; set; }
        public string? Feature3 { get; set; }
        public string ImageUrl { get; set; }
    }
}
