// CLAIM: d20 slide 9 — (Garage)c (c is Car): Garage and Car have no inheritance relation, cannot convert
using System;

class Vehicle
{
    protected string plate;
    protected int wheels;
    private static int count = 0;
    public Vehicle(string plate, int wheels)
    {
        this.plate = plate;
        this.wheels = wheels;
        count++;
    }
    public string GetPlate() { return plate; }
    public override string ToString() { return plate + " (" + wheels + " wheels)"; }
}
class Car : Vehicle
{
    private int seats;
    public Car(string plate, int seats) : base(plate, 4)
    {
        this.seats = seats;
    }
    public int GetSeats() { return seats; }
    public override string ToString()
    {
        return base.ToString() + ", " + seats + " seats";
    }
}
class Garage
{
    private Vehicle[] arr;
    private int count;
    public Garage(Vehicle[] arr, int count) { this.arr = arr; this.count = count; }
    public int GetCount() { return count + arr.Length - arr.Length; }
}

class Program
{
    static void Main()
    {
        Car c = new Car("C1", 5);
        Garage g = (Garage)c;
    }
}
