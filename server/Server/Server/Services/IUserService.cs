using Server.Models;

namespace Server.Services
{
    public interface IUserService
    {
       Task< bool> AddUser(User user);
        Task<User> LoginUser(string Password, string userName);



    }
}
