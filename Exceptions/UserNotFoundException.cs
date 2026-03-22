namespace APBD_Cw1_s29792.Exceptions;

public class UserNotFoundException(int userId)
    : ItemNotFoundException(userId)
{
    protected override string ObjectType { get; set; } = "User";
}