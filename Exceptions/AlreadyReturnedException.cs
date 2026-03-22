using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Exceptions;

public class AlreadyReturnedException(Rental rental)
    : Exception($"Equipment {rental.RentedItem.Id} has already been returned by user {rental.Renter.Name} {rental.Renter.Surname}");