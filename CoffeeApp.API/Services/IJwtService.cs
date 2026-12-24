using CoffeeApp.API.Entities;

namespace CoffeeApp.API.Services
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(AppUser user);

    }
}
