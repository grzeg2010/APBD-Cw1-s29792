namespace APBD_Cw1_s29792.Exceptions;

public class NoRentalException(int userId, int equipmentId)
    : Exception($"User {userId} doesn't currently rent equipment {equipmentId}");