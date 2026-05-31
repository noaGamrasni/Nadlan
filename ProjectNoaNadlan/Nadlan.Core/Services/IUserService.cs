using Nadlan.Core.Models;
using System.Threading.Tasks;

namespace Nadlan.Core.Services
{
    public interface IUserService
    {
        Task<User?> GetByUserNameAsync(string userName, string password);
        Task<User> AddUserAsync(User user);
    }
}

