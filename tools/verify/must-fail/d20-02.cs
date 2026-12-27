// CLAIM: d20 slide 6 — Console.WriteLine(v.GetSeats()) through a Vehicle reference: Vehicle has no GetSeats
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
        Console.WriteLine(v.GetPlate());
        Console.WriteLine(v);
        Console.WriteLine(v.GetSeats());   // error
    }
}
