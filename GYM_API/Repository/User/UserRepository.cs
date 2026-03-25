using Microsoft.EntityFrameworkCore;

namespace GYM_API.Repository.User;

public class UserRepository(GYMContext context)
{
    private readonly GYMContext _context = context;

    public Task<List<Model.User>> GetAllUsers() 
    {
        var query = _context.Users.ToQueryString();
        return _context.Users.AsNoTracking().ToListAsync();
    }

    public Task<List<Model.User>> GetUsersById(int id)
    {
        var query = _context.Users.Where(user => user.Id == id).ToQueryString();
        return _context.Users.AsNoTracking().Where(user => user.Id == id).ToListAsync();
    }

    public async Task CreateUser(Model.User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
}
