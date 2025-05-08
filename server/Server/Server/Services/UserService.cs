using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Server.Models;
using Server.Repository;
using System.Drawing;

namespace Server.Services
{
    public class UserService: IUserService
    {
       
            private readonly PasswordHasher<User> _passwordHasher;
            private readonly IUserRepository _userRepository;
            private readonly ILogger<UserService> _logger;

            public UserService(IUserRepository userRepository, ILogger<UserService> logger)
            {
                _passwordHasher = new PasswordHasher<User>();
                _userRepository = userRepository;
                _logger = logger;
            }

            public async Task<bool> AddUser(User user)
            {
                try
                {
                    user.Password = _passwordHasher.HashPassword(user, user.Password);
                    await _userRepository.AddUser(user);
                    return true; 
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while adding user.");
                    throw new Exception("An error occurred while adding the user. Details: " + ex.Message);
                }
            }

            public async Task<User> LoginUser(string Password, string userName)
            {
                try
                {
                    var listUser = await _userRepository.GetAllUser();

                    var user = listUser.FirstOrDefault(x => x.Email == userName);
                    if (user == null)
                        return null;

                    var isPasswordValid = _passwordHasher.VerifyHashedPassword(user, user.Password, Password) == PasswordVerificationResult.Success;
                    if (!isPasswordValid)
                        return null;

                    return user;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while logging in user with username: " + userName);
                    throw new Exception("An error occurred while logging in. Details: " + ex.Message);
                }
            }
        }


    }

