// CLAIM: d18 slide 9 — Car.Info() uses plate, but plate is PRIVATE in Vehicle, so it is not accessible in Car
using System;

class Vehicle
{
    private string plate;          // private (the slide's "what if" case)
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
    // in Car (slide 9)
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
