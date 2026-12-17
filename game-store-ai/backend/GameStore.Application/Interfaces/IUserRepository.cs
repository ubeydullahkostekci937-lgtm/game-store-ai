using System.Collections.Generic;
using System.Threading.Tasks;
using GameStore.Domain.Entities;

namespace GameStore.Application.Interfaces;

public interface IUserRepository
{
    Task<UserAccount?> FindByEmailOrUsernameAsync(string emailOrUsername);
    Task<bool> ExistsAsync(string username, string email);
    Task<UserAccount> AddAsync(UserAccount user);
    Task<IReadOnlyList<UserAccount>> GetAllAsync();
}
