using System.Drawing;
using System.Net.Sockets;

public sealed class ParkingLot
{
    private readonly object lotLock = new();
    private readonly List<ParkingSpot> spots;
    private readonly ISpotFinder spotFinder;
    private readonly IPricing pricing;
    private readonly TimeProvider clock;
    private readonly Dictionary<Guid, Ticket> openTickets = new();

    public ParkingLot(
        IEnumerable<ParkingSpot> spots,
        ISpotFinder spotFinder,
        IPricing pricing,
        TimeProvider clock)
    {
        this.spots = spots.ToList();
        this.spotFinder = spotFinder;
        this.pricing = pricing;
        this.clock = clock;
    }

    // Gives the vehicle a spot and a ticket. Returns null when no spot fits.
    public Ticket? TryPark(Vehicle vehicle)
    {
        Ticket? ticket = null;

        lock (lotLock)
        {
            var parkingSpot = spotFinder.Find(spots, vehicle);
            if (parkingSpot is not null && parkingSpot.IsFree && parkingSpot.Fits(vehicle))
            {
                parkingSpot.Park(vehicle);
                ticket = new Ticket(Guid.NewGuid(), vehicle, parkingSpot, clock.GetUtcNow());
                openTickets[ticket.TicketId] = ticket;
            }
        }

        return ticket;
    }

    // Frees the spot and returns the fee.
    // Throws InvalidOperationException when the ticket is unknown or was already used.
    public decimal Leave(Guid ticketId)
    {
        lock (lotLock)
        {
            if (openTickets.TryGetValue(ticketId, out Ticket? ticket))
            {
                var price = pricing.CalculateFee(ticket, clock.GetUtcNow());
                ticket.Spot.Clear();
                openTickets.Remove(ticketId);
                return price;
            }

            else
            {
                throw new InvalidOperationException();
            }
        }        
    }

    public int CountFreeSpots(SpotSize size)
    {
        lock (lotLock)
        {
            return spots
                .Where(spot => spot.IsFree && spot.Size == size)
                .Count();
        }
    }
}
