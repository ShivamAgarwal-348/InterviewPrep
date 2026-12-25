using System.Collections.Concurrent;

public sealed class Checks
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
        Check("The first car gets the medium spot on floor 0", "F0-M1", () =>
        {
            var lot = CreateSmallLot(new ManualClock());
            return lot.TryPark(Car("CAR-1"))?.Spot.SpotId;
        });

        Check("The second car gets the large spot on floor 1", "F1-L1", () =>
        {
            var lot = CreateSmallLot(new ManualClock());
            lot.TryPark(Car("CAR-1"));
            return lot.TryPark(Car("CAR-2"))?.Spot.SpotId;
        });

        Check("The third car finds no spot that fits", null, () =>
        {
            var lot = CreateSmallLot(new ManualClock());
            lot.TryPark(Car("CAR-1"));
            lot.TryPark(Car("CAR-2"));
            return lot.TryPark(Car("CAR-3"))?.Spot.SpotId;
        });

        Check("A motorcycle gets the small spot", "F0-S1", () =>
        {
            var lot = CreateSmallLot(new ManualClock());
            return lot.TryPark(new Vehicle("BIKE-1", VehicleType.Motorcycle))?.Spot.SpotId;
        });

        Check("The ticket has the time the car came in", "10:00", () =>
        {
            var lot = CreateSmallLot(new ManualClock());
            return lot.TryPark(Car("CAR-1"))?.EnteredAt.ToString("HH:mm");
        });

        Check("2 hours 20 minutes costs 150 for a car", 150m, () => FeeFor(VehicleType.Car, new TimeSpan(2, 20, 0)));
        Check("10 minutes costs 50 for a car", 50m, () => FeeFor(VehicleType.Car, TimeSpan.FromMinutes(10)));
        Check("Exactly 2 hours costs 100 for a car", 100m, () => FeeFor(VehicleType.Car, TimeSpan.FromHours(2)));
        Check("3 hours costs 300 for a truck", 300m, () => FeeFor(VehicleType.Truck, TimeSpan.FromHours(3)));

        Check("Free medium spots before, while parked and after", "1, 0, 1", () =>
        {
            var lot = CreateSmallLot(new ManualClock());
            int before = lot.CountFreeSpots(SpotSize.Medium);
            Ticket ticket = lot.TryPark(Car("CAR-1"))!;
            int whileParked = lot.CountFreeSpots(SpotSize.Medium);
            lot.Leave(ticket.TicketId);
            return $"{before}, {whileParked}, {lot.CountFreeSpots(SpotSize.Medium)}";
        });

        Check("The same ticket can't be used twice", "InvalidOperationException", () =>
        {
            var lot = CreateSmallLot(new ManualClock());
            Ticket ticket = lot.TryPark(Car("CAR-1"))!;
            lot.Leave(ticket.TicketId);
            return NameOfException(() => lot.Leave(ticket.TicketId));
        });

        Check("An unknown ticket is refused", "InvalidOperationException", () =>
        {
            var lot = CreateSmallLot(new ManualClock());
            return NameOfException(() => lot.Leave(Guid.NewGuid()));
        });

        Check("200 cars at 8 gates, 100 spots, 30 rounds", "every round: 100 cars in 100 different spots", ParkFromManyGates);

        Console.WriteLine();
        Console.WriteLine(failed == 0 ? $"ALL {passed} CHECKS PASSED" : $"{passed} passed, {failed} still to fix");
    }

    private static string ParkFromManyGates()
    {
        for (int round = 1; round <= 30; round++)
        {
            var mediumSpots = Enumerable.Range(1, 100)
                .Select(number => new ParkingSpot($"F0-M{number}", 0, SpotSize.Medium));
            var lot = new ParkingLot(mediumSpots, new LowestFloorFirst(), new HourlyPricing(PricePerHour), new ManualClock());
            var tickets = new ConcurrentBag<Ticket>();
            string? problem = null;
            using var startLine = new Barrier(8);

            var gates = Enumerable.Range(1, 8).Select(gate => new Thread(() =>
            {
                startLine.SignalAndWait();

                try
                {
                    for (int carNumber = 1; carNumber <= 25; carNumber++)
                    {
                        if (lot.TryPark(Car($"GATE{gate}-{carNumber}")) is Ticket ticket)
                        {
                            tickets.Add(ticket);
                        }
                    }
                }
                catch (Exception exception)
                {
                    problem = exception.GetType().Name;
                }
            })).ToList();

            gates.ForEach(gate => gate.Start());
            gates.ForEach(gate => gate.Join());

            int differentSpots = tickets.Select(ticket => ticket.Spot.SpotId).Distinct().Count();

            if (problem == nameof(NotImplementedException))
            {
                throw new NotImplementedException();
            }

            if (problem is not null)
            {
                return $"round {round}: {problem}";
            }

            if (tickets.Count != 100 || differentSpots != 100)
            {
                return $"round {round}: {tickets.Count} cars in {differentSpots} different spots";
            }
        }

        return "every round: 100 cars in 100 different spots";
    }

    private static decimal FeeFor(VehicleType vehicleType, TimeSpan duration)
    {
        var enteredAt = new DateTimeOffset(2026, 12, 25, 10, 0, 0, TimeSpan.Zero);
        var spot = new ParkingSpot("F0-L1", 0, SpotSize.Large);
        var ticket = new Ticket(Guid.NewGuid(), new Vehicle("ANY", vehicleType), spot, enteredAt);
        return new HourlyPricing(PricePerHour).CalculateFee(ticket, enteredAt + duration);
    }

    private static ParkingLot CreateSmallLot(ManualClock clock)
    {
        var spots = new List<ParkingSpot>
        {
            new("F1-L1", 1, SpotSize.Large),
            new("F0-S1", 0, SpotSize.Small),
            new("F0-M1", 0, SpotSize.Medium)
        };

        return new ParkingLot(spots, new LowestFloorFirst(), new HourlyPricing(PricePerHour), clock);
    }

    private static Vehicle Car(string plateNumber) => new(plateNumber, VehicleType.Car);

    private static string NameOfException(Action action)
    {
        try
        {
            action();
            return "no exception";
        }
        catch (NotImplementedException)
        {
            throw;
        }
        catch (Exception exception)
        {
            return exception.GetType().Name;
        }
    }

    private void Check(string name, object? expected, Func<object?> getActual)
    {
        string result;

        try
        {
            object? actual = getActual();
            result = Equals(actual, expected) ? "PASS" : $"FAIL (expected {expected ?? "no ticket"}, got {actual ?? "no ticket"})";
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
