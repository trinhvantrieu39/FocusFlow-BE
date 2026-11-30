using FocusFlow.API.Models.Entities;

namespace FocusFlow.API.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(long id);
        Task AddAsync(User user);
    }
}
