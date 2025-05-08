using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Repository
{
    public class UserRepository: IUserRepository
    {
        private readonly DBContext _DbContext;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(DBContext DbContext, ILogger<UserRepository> logger)
        {
            _passwordHasher = new PasswordHasher<User>();
            _DbContext = DbContext;
            _logger = logger;
        }

       
        public async Task AddUser(User user)
        {
            try
            {
                await _DbContext.AddAsync(user); 
                await _DbContext.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "Error occurred while adding user.");
                throw new Exception("An error occurred while adding the user. Details: " + ex.Message);
            }
        }

        
        public async Task<List<User>> GetAllUser()
        {
            try
            {
                return await _DbContext.Users.ToListAsync(); 
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "Error occurred while getting all users.");
                throw new Exception("An error occurred while retrieving all users. Details: " + ex.Message);
            }
        }






    }
}
