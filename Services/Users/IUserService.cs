using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Services;

public interface IUserService
{
    public void AddUser(User newUser);
    public User GetUserById(int userId);
    public List<User> ListUsers();
}