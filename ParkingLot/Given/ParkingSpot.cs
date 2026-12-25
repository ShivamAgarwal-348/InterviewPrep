public enum SpotSize { Small, Medium, Large }

public sealed class ParkingSpot
{
    public ParkingSpot(string spotId, int floorNumber, SpotSize size)
    {
        SpotId = spotId;
        FloorNumber = floorNumber;
        Size = size;
    }

    public string SpotId { get; }
    public int FloorNumber { get; }
    public SpotSize Size { get; }
    public Vehicle? ParkedVehicle { get; private set; }
    public bool IsFree => ParkedVehicle is null;

    public bool Fits(Vehicle vehicle) => vehicle.Type switch
    {
        VehicleType.Motorcycle => true,
        VehicleType.Car => Size is SpotSize.Medium or SpotSize.Large,
        VehicleType.Truck => Size is SpotSize.Large,
        _ => false
    };

    public void Park(Vehicle vehicle)
    {
        if (!IsFree)
        {
            throw new InvalidOperationException($"Spot {SpotId} is already taken.");
        }

        ParkedVehicle = vehicle;
    }

    public void Clear()
    {
        ParkedVehicle = null;
    }
}
