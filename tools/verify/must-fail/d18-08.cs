// CLAIM: d18 slide 18 — forgetting : base(...) when Vehicle has no parameterless constructor: there is no Vehicle() for the implicit base()
using System;

// Vehicle has ONLY Vehicle(string plate, int wheels)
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
class Car : Vehicle
{
    private int seats;
    public Car(string plate, int seats)   // INVALID: ": base(plate, 4)" forgotten -> implicit base() -> no Vehicle()
    {
        this.seats = seats;
    }
    public int GetSeats() { return seats; }
}
class Program
{
    static void Main()
    {
        Car c = new Car("11-222-33", 5);
        Console.WriteLine(c.GetSeats());
    }
}
