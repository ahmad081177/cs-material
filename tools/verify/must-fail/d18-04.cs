// CLAIM: d18 slide 15 — Car with NO constructor at all: the implicit default constructor calls base(), but Vehicle has ONLY Vehicle(string, int)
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
class Car : Vehicle                  // INVALID: no constructor -> hidden Car() : base() -> no Vehicle()
{
    private int seats;
    public int GetSeats() { return seats; }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("start");
    }
}
