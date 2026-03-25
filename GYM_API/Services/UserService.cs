using GYM_API.Model;
using GYM_API.Repository.User;

namespace GYM_API.Services;

public class UserService(UserRepository repository)
{
    public Task<List<User>> GetAllUsers() 
    {        
       return repository.GetAllUsers();
    }

    public Task<List<User>> GetUsersById(int id)
    {
        return repository.GetUsersById(id);
    }

    public async Task CreateUser(User user)
    {
        await repository.CreateUser(user);
    }
}