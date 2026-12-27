// CLAIM: d20 HW Q4 row 5 — Vehicle d = c; Console.WriteLine(d.GetSeats()); reference type Vehicle has no GetSeats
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
class Truck : Vehicle
{
    private double load;
    public Truck(string plate, double load) : base(plate, 6)
    {
        this.load = load;
    }
    public double GetLoad() { return load; }
    public override string ToString()
    {
        return base.ToString() + ", load " + load;
    }
}

class Program
{
    static void Main()
    {
        Vehicle a = new Truck("T5", 7); Vehicle b = new Car("C3", 2); Car c = new Car("C8", 6);
        Vehicle d = c;
        Console.WriteLine(d.GetSeats());
    }
}
