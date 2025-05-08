using Server.Models;

namespace Server.Repository
{
    public interface IUserRepository
    {
       Task AddUser(User user);
        Task<List<User>> GetAllUser();
       


    }
}
