// CLAIM: d20 slide 7 — Car c1 = v; (v is Vehicle): no implicit Vehicle -> Car conversion, explicit cast missing
using System;

class Vehicle
{
    protected string plate;
    protected int wheels;
    private static int count = 0;
    public Vehicle(string plate, int wheels)
    {
        this.plate = plate;
        this.wheels = wheels;
        count++;
    }
    public string GetPlate() { return plate; }
    public override string ToString() { return plate + " (" + wheels + " wheels)"; }
}
class Car : Vehicle
{
    private int seats;
    public Car(string plate, int seats) : base(plate, 4)
    {
        this.seats = seats;
    }
    public int GetSeats() { return seats; }
    public override string ToString()
    {
        return base.ToString() + ", " + seats + " seats";
    }
}

class Program
{
    static void Main()
    {
        Vehicle v = new Car("C1", 5);
        Car c1 = v;          // error
        Car c2 = (Car)v;     // OK
        Console.WriteLine(c2.GetSeats());
        Console.WriteLine(((Car)v).GetSeats());
    }
}
