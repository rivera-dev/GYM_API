using GYM_API.Model;
using GYM_API.Repository;
using GYM_API.Repository.User;

namespace GYM_API.Services;

public class UserService
{
    private UserRepository _userRepository;
    public UserService(UserRepository repository) 
    {
        _userRepository = repository;
    }

    public Task<List<User>> GetAllUsers() 
    {        
       return _userRepository.GetAllUsers();
    }
}
