using Microsoft.EntityFrameworkCore;

namespace GYM_API.Repository.User;

public class UserRepository(GYMContext context)
{
    private readonly GYMContext _context = context;

    public Task<List<Model.User>> GetAllUsers() 
    {
        return _context.Users.ToListAsync();
    }
}
