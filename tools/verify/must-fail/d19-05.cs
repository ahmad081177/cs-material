// CLAIM: d19 slide 23 (line 7) — count++ inside Bike: count is private in Vehicle
using System;

class Vehicle
{
    private static int count = 0;
    protected string plate;
    protected int wheels;
    public Vehicle(string plate, int wheels)
    {
        this.plate = plate;
        this.wheels = wheels;
        count++;
    }
    public static int GetCount() { return count; }
    public override string ToString()
    {
        return plate + " (" + wheels + " wheels)";
    }
}
class Bike : Vehicle
{
    private bool electric;
    public Bike(string plate, bool electric) : base(plate, 2)
    {
        this.electric = electric;
        count++;   // ERROR (the only one; lines 9 and 11 are corrected)
    }
    public override string ToString()
    {
        return base.ToString() + " e=" + electric;
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine(new Bike("BK-1", true));
    }
}
