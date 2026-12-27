// CLAIM: d18 slide 18 — base(plate, 4); written INSIDE the constructor body is a compile error (it must come after the header: ) : base(plate, 4))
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
    public Car(string plate, int seats)
    {
        base(plate, 4);              // INVALID: base(...) cannot be called inside the body
        this.seats = seats;
    }
    public int GetSeats() { return seats; }
}
class Program
{
    static void Main()
    {
        Car c = new Car("11-222-33", 5);
        Console.WriteLine(c.GetPlate());
    }
}
