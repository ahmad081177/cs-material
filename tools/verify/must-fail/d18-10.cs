// CLAIM: d18 slide 19 (quiz option 1) — public Car(int s) { seats = s; } calls the implicit base(), but Vehicle has ONLY Vehicle(string, int)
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
    public Car(int s) { seats = s; }   // INVALID: implicit base(), no Vehicle()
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
