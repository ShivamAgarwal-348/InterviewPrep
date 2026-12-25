public enum VehicleType { Motorcycle, Car, Truck }

public sealed record Vehicle(string PlateNumber, VehicleType Type);
