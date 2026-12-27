// CLAIM: d18 slide 19 (quiz option 3) — public Car(int s) { base("none", 4); seats = s; } — base(...) cannot be written inside the body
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
    public string GetPlate() { return plate; }
    public int GetWheels() { return wheels; }
}
class Car : Vehicle
{
    private int seats;
    public Car(int s) { base("none", 4); seats = s; }   // INVALID: base(...) inside the body
    public int GetSeats() { return seats; }
}
class Program
{
    static void Main()
    {
        Car c = new Car(5);
        Console.WriteLine(c.GetSeats());
    }
}
