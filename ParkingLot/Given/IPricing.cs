public interface IPricing
{
    decimal CalculateFee(Ticket ticket, DateTimeOffset leftAt);
}
