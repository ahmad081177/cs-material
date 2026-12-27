// CLAIM: d20 slide 10 row 7 — Console.WriteLine(v1.GetSeats()); (v1 is Vehicle): GetSeats is not in Vehicle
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
        Vehicle v1 = new Car("C1", 5);   Vehicle v2 = new Truck("T1", 10);   Car c1 = new Car("C2", 4);
        Console.WriteLine(v1.GetSeats());
    }
}
