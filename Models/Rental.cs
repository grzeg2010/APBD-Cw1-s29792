namespace APBD_Cw1_s29792.Models;

public class Rental(User renter, Equipment rentedItem, int allowedDays)
{
    public User Renter { get; } = renter;
    public Equipment RentedItem { get; } = rentedItem;
    public DateTime StartTime { get; } = DateTime.Now;
    public DateTime ExpectedReturnTime { get; } = DateTime.Now.AddDays(allowedDays);
    public double BasePrice { get; } = allowedDays * 1.5; // TODO make changeable
    public double? Penalty { get; private set; } = null;

    public DateTime? ActualReturnTime { get; private set; } = null;
    public TimeSpan? RentalDuration => ActualReturnTime.HasValue // TODO check if it refreshes everytime it is accessed
        ? ActualReturnTime.Value - StartTime
        : null;
    public bool? IsReturnedOnTime => ActualReturnTime.HasValue
        ? ActualReturnTime.Value < ExpectedReturnTime.AddHours(1) // assuming that return takes time. user could come in at the last minute
        : null;

    public void SetActualReturnTime()
    {
        if (ActualReturnTime != null)
        {
            // TODO throw exception for trying to return item twice
        }

        ActualReturnTime = DateTime.Now;
    }
    
    // TODO penalty
}