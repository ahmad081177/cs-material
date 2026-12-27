// CLAIM: d18 slide 15 — public Car(int seats) { this.seats = seats; } calls the implicit base(), but Vehicle has ONLY Vehicle(string, int)
using System;

// Vehicle has ONLY Vehicle(string plate, int wheels)
class Vehicle
{
    protected string plate;
    protected int wheels;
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
    public Car(int seats)            // INVALID: implicit : base() but there is no Vehicle()
    {
        this.seats = seats;
    }
    public int GetSeats() { return seats; }
}
class Program
{
    static void Main()
    {
        Car c = new Car(7);
        Console.WriteLine(c.GetSeats());
    }
}
