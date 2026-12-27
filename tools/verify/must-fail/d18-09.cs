// CLAIM: d18 slide 18 — a PRIVATE base field used by name in the derived class is not accessible
using System;

class Vehicle
{
    private string plate;            // private base field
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
    public Car(string plate, int seats) : base(plate, 4)
    {
        this.seats = seats;
    }
    public int GetSeats() { return seats; }
    public string Info()
    {
        return plate + " seats=" + seats;   // INVALID: plate is private in Vehicle
    }
}
class Program
{
    static void Main()
    {
        Car c = new Car("11-222-33", 5);
        Console.WriteLine(c.Info());
    }
}
