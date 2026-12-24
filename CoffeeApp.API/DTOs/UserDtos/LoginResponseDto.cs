namespace CoffeeApp.API.DTOs.UserDtos
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public DateTime ExpireTime { get; set; }
    }
}
