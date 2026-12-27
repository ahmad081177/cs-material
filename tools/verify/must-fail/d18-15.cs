// CLAIM: d18 HW Q3 (d) — in Main: Console.WriteLine(c.plate); — protected is closed to Main
using System;

class Vehicle
{
    protected string plate;
    private int km;
    public int GetKm() { return km; }
    // constructor omitted (as on the sheet) -> default Vehicle()
}
class Car : Vehicle
{
}
class Program
{
    static void Main()
    {
        Car c = new Car();
        Console.WriteLine(c.plate);  // INVALID: plate is protected
    }
}
