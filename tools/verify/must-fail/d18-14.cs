// CLAIM: d18 HW Q3 (b) — inside Car: km = km + 10; — km is private in Vehicle, so Car cannot use its name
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
    public void Drive()
    {
        km = km + 10;                // INVALID: km is private in Vehicle
    }
}
class Program
{
    static void Main()
    {
        Car c = new Car();
        c.Drive();
        Console.WriteLine(c.GetKm());
    }
}
