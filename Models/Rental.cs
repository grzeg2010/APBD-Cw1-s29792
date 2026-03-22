using APBD_Cw1_s29792.Enums;
using APBD_Cw1_s29792.Exceptions;

namespace APBD_Cw1_s29792.Models;

// i've been thinking about adding unique numeric id for rental. but i think Renter + RentedItem + StartTime
// will be a good key
public class Rental(User renter, Equipment rentedItem, int allowedDays)
{
    public User Renter { get; } = renter;
    public Equipment RentedItem { get; } = rentedItem;
    public DateTime StartTime { get; } = DateTime.Now;
    public DateTime ExpectedReturnTime { get; } = DateTime.Now.AddDays(allowedDays);
    public double BasePrice { get; } = allowedDays * (int)Pricing.Base;
    public double? Penalty { get; set; } = null;

    public DateTime? ActualReturnTime { get; private set; } = null;
    
    public TimeSpan? RentalDuration => ActualReturnTime.HasValue // TODO check if it refreshes everytime it is accessed
        ? ActualReturnTime.Value - StartTime
        : null;
    
    public bool? IsReturnedOnTime => ActualReturnTime.HasValue
        ? ActualReturnTime.Value < ExpectedReturnTime
        : null;

    public void SetActualReturnTime()
    {
        if (ActualReturnTime != null)
        {
            throw new AlreadyReturnedException(this);
        }

        ActualReturnTime = DateTime.Now;
    }

    public override string ToString()
    {
        return $"RENTAL:[\n\t{Renter}:\n\t{RentedItem}\n\trented for {RentalDuration}\n\tprice: {BasePrice + Penalty}\n]";
    }
}