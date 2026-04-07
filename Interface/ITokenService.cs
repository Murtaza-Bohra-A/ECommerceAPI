using Microsoft.AspNetCore.Identity;
using ECommerceAPI.Models;

namespace ECommerceAPI.Interface
{
    public interface ITokenService
    {
        string GenerateToken(Entities.User user);

        string HashPassword(string password);
    }
}
