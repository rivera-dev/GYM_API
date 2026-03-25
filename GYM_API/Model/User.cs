namespace GYM_API.Model;

public class User
{
    public long Id { get; set; }
    public required string Mail { get; set; }
    public required string Phone { get; set; }
    public required string Name { get; set; }
    public required string Password { get; set; }
    public bool Active { get; set; }
}
