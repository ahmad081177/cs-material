// CLAIM: d18 HW Q4 (E) — Vehicle v = new Vehicle("AB-1", 4); v.GetPower(); — Vehicle has no method GetPower (only Tractor adds it)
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
}
class Tractor : Vehicle
{
    private int power;
    public Tractor(string plate, int power) : base(plate, 4)
    {
        this.power = power;
    }
    public Tractor(string plate) : this(plate, 50) { }
    public int GetPower() { return power; }
}
class Program
{
    static void Main()
    {
        // (E) in Main (GetPower is written in Tractor)
        Vehicle v = new Vehicle("AB-1", 4);
        Console.WriteLine(v.GetPower());   // INVALID: Vehicle has no GetPower
    }
}
