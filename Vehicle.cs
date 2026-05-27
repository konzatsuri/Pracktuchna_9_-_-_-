namespace StudentGroupManagement2;

public abstract class Vehicle
{
    public string Brand { get; set; }
    public int Year { get; set; }

    public Vehicle(string brand, int year)
    {
        Brand = brand;
        Year = year;
    }

    public virtual string GetVehicleInfo()
    {
        return $"{Brand} ({Year})";
    }
}

public class Car : Vehicle
{
    public int PassengerCapacity { get; set; }

    public Car(string brand, int year, int passengerCapacity) : base(brand, year)
    {
        PassengerCapacity = passengerCapacity;
    }

    public override string GetVehicleInfo()
    {
        return $"Легковий: {base.GetVehicleInfo()} | Місць: {PassengerCapacity}";
    }
}

public class Bus : Vehicle
{
    public int RouteNumber { get; set; }

    public Bus(string brand, int year, int routeNumber) : base(brand, year)
    {
        RouteNumber = routeNumber;
    }

    public override string GetVehicleInfo()
    {
        return $"Автобус: {base.GetVehicleInfo()} | Маршрут: {RouteNumber}";
    }
}

public class Truck : Vehicle
{
    public double LoadCapacity { get; set; }

    public Truck(string brand, int year, double loadCapacity) : base(brand, year)
    {
        LoadCapacity = loadCapacity;
    }

    public override string GetVehicleInfo()
    {
        return $"Вантажівка: {base.GetVehicleInfo()} | Вантажопідйомність: {LoadCapacity}т";
    }
}
