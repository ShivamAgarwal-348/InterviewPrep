// The first minutes are free. After that, the original pricing rule takes over.
// It must be possible to create it like this:
//   new FirstMinutesFreePricing(new HourlyPricing(pricePerHour), TimeSpan.FromMinutes(30))
public sealed class FirstMinutesFreePricing : IPricing
{
    private IPricing originalPricing;
    private TimeSpan freeTime;

    public FirstMinutesFreePricing(IPricing originalPricing, TimeSpan freeTime)
    {
        this.freeTime = freeTime;
        this.originalPricing = originalPricing;
    }

    public decimal CalculateFee(Ticket ticket, DateTimeOffset leftAt)
    {
        if (leftAt.Subtract(freeTime) <= ticket.EnteredAt)
        {
            return 0;
        }

        return originalPricing.CalculateFee(ticket, leftAt.Subtract(freeTime));
    }
}
