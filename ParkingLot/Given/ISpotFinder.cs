public interface ISpotFinder
{
    ParkingSpot? Find(IEnumerable<ParkingSpot> spots, Vehicle vehicle);
}
