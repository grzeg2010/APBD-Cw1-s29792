using APBD_Cw1_s29792.Exceptions;
using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = [];
    
    public void AddUser(User newUser)
    {
        _users.Add(newUser);
    }

    public User GetUserById(int userId)
    {
        return _users.FirstOrDefault(user => user.Id == userId)
               ?? throw new UserNotFoundException(userId);
    }

    public List<User> ListUsers()
    {
        return [.._users];
    }
}