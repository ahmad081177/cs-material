// CLAIM: d18 HW Q4 (A) — public Tractor(int power) { this.power = power; } calls the implicit base(), but Vehicle has ONLY Vehicle(string, int)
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
    // (A) in Tractor
    public Tractor(int power)        // INVALID: implicit base(), no Vehicle()
    {
        this.power = power;
    }
    public int GetPower() { return power; }
}
class Program
{
    static void Main()
    {
        Tractor t = new Tractor(80);
        Console.WriteLine(t.GetPower());
    }
}
