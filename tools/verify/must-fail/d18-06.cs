// CLAIM: d18 slide 18 — class Car extends Vehicle is Java syntax, not C# (C# uses class Car : Vehicle)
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
class Car extends Vehicle            // INVALID: Java syntax
{
    private int seats;
    public Car(string plate, int seats) : base(plate, 4)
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
        Console.WriteLine(c.GetPlate());
    }
}
