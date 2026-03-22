namespace APBD_Cw1_s29792.Exceptions;

public class RentingLimitException(int userId)
    : Exception($"User {userId} has reached the limit of items rented at once");