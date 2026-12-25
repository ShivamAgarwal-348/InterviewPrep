public sealed class HourlyPricing : IPricing
{
    private readonly IReadOnlyDictionary<VehicleType, decimal> pricePerHour;

    public HourlyPricing(IReadOnlyDictionary<VehicleType, decimal> pricePerHour)
    {
        this.pricePerHour = pricePerHour;
    }

    public decimal CalculateFee(Ticket ticket, DateTimeOffset leftAt)
    {
        // TODO 1: every started hour counts as a full hour.
        // 2 hours 20 minutes is charged as 3 hours. 10 minutes is charged as 1 hour.

        var hoursParked = (decimal)Math.Ceiling((leftAt - ticket.EnteredAt).TotalHours);
        var cost = hoursParked * pricePerHour[ticket.Vehicle.Type];
        return cost;
    }
}
