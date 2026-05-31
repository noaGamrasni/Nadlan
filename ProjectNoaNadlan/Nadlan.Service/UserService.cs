using Nadlan.Core.Models;
using Nadlan.Core.Repositories;
using Nadlan.Core.Services;
using System.Threading.Tasks;

namespace Nadlan.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> GetByUserNameAsync(string userName, string password)
        {
            return await _userRepository.GetByUserNameAsync(userName, password);
        }

        public async Task<User> AddUserAsync(User user)
        {
            var created = await _userRepository.AddUserAsync(user);
            await _userRepository.SaveAsync();
            return created;
        }
    }
}

