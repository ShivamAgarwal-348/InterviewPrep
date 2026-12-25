public sealed class LowestFloorFirst : ISpotFinder
{
    public ParkingSpot? Find(IEnumerable<ParkingSpot> spots, Vehicle vehicle)
    {
        return spots
            .Where(spot => spot.IsFree && spot.Fits(vehicle))
            .OrderBy(spot => spot.FloorNumber)
            .ThenBy(spot => spot.Size)
            .FirstOrDefault();
    }
}
