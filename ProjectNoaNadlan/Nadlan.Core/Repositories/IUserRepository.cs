using Nadlan.Core.Models;
using System.Threading.Tasks;

namespace Nadlan.Core.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUserNameAsync(string userName, string password);
        Task<User> AddUserAsync(User user);
        Task SaveAsync();
    }
}

