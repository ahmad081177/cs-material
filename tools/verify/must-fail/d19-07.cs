// CLAIM: d19 slide 23 (line 11) — Console.WriteLine(...) instead of return: the method must return a string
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
    }
    public override string ToString()
    {
        Console.WriteLine(base.ToString() + " e=" + electric);
    }   // ERROR (the only one; lines 7 and 9 are corrected)
}
class Program
{
    static void Main()
    {
        Console.WriteLine(new Bike("BK-1", true));
    }
}
