namespace CoffeeApp.API.DTOs.ContactInfoDtos
{
    public class UpdateContactInfoDto
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public string MapUrl { get; set; }
        public string? FollowText { get; set; }
        public string? NewsletterText { get; set; }
    }
}
