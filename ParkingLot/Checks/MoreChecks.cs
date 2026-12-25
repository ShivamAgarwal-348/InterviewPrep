// More checks for the parking lot.
// To run them, add this line at the end of Program.cs:
//   new MoreChecks().RunAll();
public sealed class MoreChecks
{
    private static readonly Dictionary<VehicleType, decimal> PricePerHour = new()
    {
        [VehicleType.Motorcycle] = 20m,
        [VehicleType.Car] = 50m,
        [VehicleType.Truck] = 100m
    };

    private int passed;
    private int failed;

    public void RunAll()
    {
        Console.WriteLine();
        Console.WriteLine("Two cars: CAR-1 comes at 10:00, CAR-2 at 11:00, and CAR-1 leaves at 12:20");
        Check("The two tickets have different IDs", true, () => ParkTwoCars().DifferentIds);
        Check("CAR-1 pays for its own 2 hours 20 minutes", 150m, () => ParkTwoCars().FirstFee);
        Check("Only the spot of CAR-1 is free again", "F0-M1 free, F1-L1 taken", () => ParkTwoCars().SpotsAfterwards);
        Check("CAR-2 can leave too, and pays for 1 hour 20 minutes", 100m, () => ParkTwoCars().SecondFee);

        Console.WriteLine();
        Console.WriteLine("The first 30 minutes are free");
        Check("20 minutes costs nothing", 0m, () => FeeFor(VehicleType.Car, TimeSpan.FromMinutes(20)));
        Check("Exactly 30 minutes costs nothing", 0m, () => FeeFor(VehicleType.Car, TimeSpan.FromMinutes(30)));
        Check("40 minutes costs 50 for a car", 50m, () => FeeFor(VehicleType.Car, TimeSpan.FromMinutes(40)));
        Check("2 hours 20 minutes costs 100 for a car", 100m, () => FeeFor(VehicleType.Car, new TimeSpan(2, 20, 0)));
        Check("1 hour costs 100 for a truck", 100m, () => FeeFor(VehicleType.Truck, TimeSpan.FromHours(1)));
        Check("The parking lot works with the new rule", 0m, () =>
        {
            var clock = new ManualClock();
            var spots = new List<ParkingSpot> { new("F0-M1", 0, SpotSize.Medium) };
            var lot = new ParkingLot(spots, new LowestFloorFirst(), CreateNewPricing(), clock);
            Ticket ticket = lot.TryPark(new Vehicle("CAR-1", VehicleType.Car))!;
            clock.MoveForward(TimeSpan.FromMinutes(20));
            return lot.Leave(ticket.TicketId);
        });

        Console.WriteLine();
        Console.WriteLine(failed == 0 ? $"ALL {passed} NEW CHECKS PASSED" : $"{passed} passed, {failed} still to fix");
    }

    private static (bool DifferentIds, decimal FirstFee, string SpotsAfterwards, decimal SecondFee) ParkTwoCars()
    {
        var clock = new ManualClock();   // starts at 10:00
        var mediumSpot = new ParkingSpot("F0-M1", 0, SpotSize.Medium);
        var largeSpot = new ParkingSpot("F1-L1", 1, SpotSize.Large);
        var lot = new ParkingLot(
            new[] { mediumSpot, largeSpot },
            new LowestFloorFirst(),
            new HourlyPricing(PricePerHour),
            clock);

        Ticket firstTicket = lot.TryPark(new Vehicle("CAR-1", VehicleType.Car))!;
        clock.MoveForward(TimeSpan.FromHours(1));
        Ticket secondTicket = lot.TryPark(new Vehicle("CAR-2", VehicleType.Car))!;
        clock.MoveForward(new TimeSpan(1, 20, 0));

        decimal firstFee = lot.Leave(firstTicket.TicketId);
        string spotsAfterwards = $"F0-M1 {Describe(mediumSpot)}, F1-L1 {Describe(largeSpot)}";
        decimal secondFee = -1;   // stays -1 when CAR-2 can't leave

        try
        {
            secondFee = lot.Leave(secondTicket.TicketId);
        }
        catch (Exception exception) when (exception is not NotImplementedException)
        {
        }

        return (firstTicket.TicketId != secondTicket.TicketId, firstFee, spotsAfterwards, secondFee);
    }

    private static string Describe(ParkingSpot spot) => spot.IsFree ? "free" : "taken";

    private static IPricing CreateNewPricing() =>
        new FirstMinutesFreePricing(new HourlyPricing(PricePerHour), TimeSpan.FromMinutes(30));

    private static decimal FeeFor(VehicleType vehicleType, TimeSpan duration)
    {
        var enteredAt = new DateTimeOffset(2026, 12, 25, 10, 0, 0, TimeSpan.Zero);
        var spot = new ParkingSpot("F0-L1", 0, SpotSize.Large);
        var ticket = new Ticket(Guid.NewGuid(), new Vehicle("ANY", vehicleType), spot, enteredAt);
        return CreateNewPricing().CalculateFee(ticket, enteredAt + duration);
    }

    private void Check(string name, object expected, Func<object> getActual)
    {
        string result;

        try
        {
            object actual = getActual();
            result = Equals(actual, expected) ? "PASS" : $"FAIL (expected {expected}, got {actual})";
        }
        catch (NotImplementedException)
        {
            result = "TODO (not written yet)";
        }
        catch (Exception exception)
        {
            result = $"FAIL ({exception.GetType().Name}: {exception.Message})";
        }

        if (result == "PASS")
        {
            passed++;
        }
        else
        {
            failed++;
        }

        Console.WriteLine($"{result}  {name}");
    }
}
