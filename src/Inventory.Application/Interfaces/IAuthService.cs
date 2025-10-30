using Inventory.Application.DTOs;

namespace Inventory.Application.Interfaces;

public interface IAuthService
{
    Task<string?> LoginAsync(LoginRequest req);
}