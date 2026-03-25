using GYM_API.Model;
using GYM_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GYM_API.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(UserService service) : ControllerBase
{
    [HttpGet]
    public async Task<List<User>> GetUsers() 
    {
        return await service.GetAllUsers();
    }

    [HttpGet("GetUserByParam")]
    public async Task<List<User>> GetUsers([FromQuery]int id)
    {
        return await service.GetUsersById(id);
    }

    [HttpPost]
    public async Task PostUser(User user) 
    {
        await service.CreateUser(user);
    }
}