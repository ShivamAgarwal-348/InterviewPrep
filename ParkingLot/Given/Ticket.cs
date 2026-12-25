public sealed record Ticket(Guid TicketId, Vehicle Vehicle, ParkingSpot Spot, DateTimeOffset EnteredAt);
