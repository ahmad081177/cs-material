// CLAIM: d19 slide 18 — public override string Describe(int x): different header, no suitable method found to override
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
    public virtual string Describe()
    {
        return "Vehicle " + plate;
    }
}
class Car : Vehicle
{
    private int seats;
    public Car(string plate, int seats) : base(plate, 4)
    {
        this.seats = seats;
    }
    public override string Describe(int x)   // ERROR: extra parameter
    {
        return "Car " + plate + ", " + seats + " seats " + x;
    }
}
class Program
{
    static void Main()
    {
        Car c = new Car("CD-22", 5);
        Console.WriteLine(c.Describe());
    }
}
