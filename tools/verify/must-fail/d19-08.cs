// CLAIM: d19 HW Q1 (b) — virtual removed from Vehicle.Horn: override in Car (and Truck) no longer compiles
using System;

class Vehicle
{
    public string Horn()   // "virtual" removed
    {
        return "beep";
    }
}
class Car : Vehicle
{
    public override string Horn()   // ERROR
    {
        return "honk";
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine(new Car().Horn());
    }
}
