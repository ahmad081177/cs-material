// CLAIM: d18 slide 16 — v.GetLoad() on a Vehicle: Vehicle has no method GetLoad (only Truck adds it)
using System;

class Vehicle
{
    protected string plate;
    protected int wheels;
    public Vehicle(string plate, int wheels)
    {
        this.plate = plate;
        this.wheels = wheels;
    }
    public string GetPlate() { return plate; }
    public int GetWheels() { return wheels; }
}
class Truck : Vehicle
{
    private double load;
    public Truck(string plate, double load) : base(plate, 6)
    {
        this.load = load;
    }
    public double GetLoad() { return load; }
    public bool IsHeavy() { return wheels > 4 && load > 10; }
}
class Program
{
    static void Main()
    {
        Vehicle v = new Vehicle("77-888-99", 2);
        Console.WriteLine(v.GetLoad());   // INVALID: Vehicle has no GetLoad
    }
}
