// CLAIM: d19 slide 5/18 — override in Car when Vehicle.Describe is NOT virtual: cannot override a non-virtual method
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
    public string Describe()   // "virtual" forgotten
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
    public override string Describe()   // ERROR
    {
        return "Car " + plate + ", " + seats + " seats";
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
