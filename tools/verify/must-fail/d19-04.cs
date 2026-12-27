// CLAIM: d19 slide 19 — ToString that prints with Console.WriteLine instead of returning: not all code paths return a value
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
    public override string ToString()
    {
        Console.WriteLine(plate + " (" + wheels + " wheels)");
    }   // ERROR: no return
}
class Program
{
    static void Main()
    {
        Vehicle v = new Vehicle("AB-11", 2);
        Console.WriteLine(v);
    }
}
