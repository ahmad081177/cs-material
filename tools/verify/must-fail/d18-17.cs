// CLAIM: d18 HW Q4 (C) — public Tractor(string plate) { base(plate, 4); power = 50; } — base(...) cannot be written inside the body
using System;

class Vehicle
{
    protected string plate;
    protected int wheels;
    // Vehicle() added ONLY to isolate the claimed error (otherwise the implicit base() would be a second error)
    public Vehicle() { plate = "none"; wheels = 4; }
    public Vehicle(string plate, int wheels)
    {
        this.plate = plate;
        this.wheels = wheels;
    }
}
class Tractor : Vehicle
{
    private int power;
    // (C) in Tractor
    public Tractor(string plate)
    {
        base(plate, 4);              // INVALID: base(...) inside the body
        power = 50;
    }
    public int GetPower() { return power; }
}
class Program
{
    static void Main()
    {
        Tractor t = new Tractor("TR-1");
        Console.WriteLine(t.GetPower());
    }
}
