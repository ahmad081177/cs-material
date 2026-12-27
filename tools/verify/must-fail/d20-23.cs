// CLAIM: d20 HW Q9 (A) — Car c = arr[i]; (arr is Vehicle[]): explicit cast missing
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
class Truck : Vehicle
{
    private double load;
    public Truck(string plate, double load) : base(plate, 6)
    {
        this.load = load;
    }
    public double GetLoad() { return load; }
    public override string ToString()
    {
        return base.ToString() + ", load " + load;
    }
}
class Garage
{
    private Vehicle[] arr;
    private int count;
    public Garage(Vehicle[] arr, int count) { this.arr = arr; this.count = count; }
    public int Seats()
    {
        int sum = 0;
        // (A)
        for (int i = 0; i < count; i++)
        {
            Car c = arr[i];
            sum += c.GetSeats();
        }
        return sum;
    }
}

class Program
{
    static void Main()
    {
        Vehicle[] arr = { new Car("C1", 5), new Truck("T1", 8), new Car("C2", 4), null, null };
        Console.WriteLine(new Garage(arr, 3).Seats());
    }
}
