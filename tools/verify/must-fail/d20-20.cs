// CLAIM: d20 HW Q5 (b) — res[k] = arr[i]; in GetTrucks: a Vehicle reference cannot be stored in a Truck cell without a cast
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
    public Truck[] GetTrucks()
    {
        int n = 0;
        for (int i = 0; i < count; i++)
        {
            if (arr[i] is Truck)
            {
                n++;
            }
        }
        Truck[] res = new Truck[n];
        int k = 0;
        for (int i = 0; i < count; i++)
        {
            if (arr[i] is Truck)
            {
                res[k] = arr[i];
                k++;
            }
        }
        return res;
    }
}

class Program
{
    static void Main()
    {
        Vehicle[] arr = { new Car("C1", 5), new Truck("T1", 10), new Vehicle("V1", 2), new Truck("T2", 10) };
        Garage g = new Garage(arr, 4);
        Truck[] res = g.GetTrucks();
        Console.WriteLine(res.Length);
    }
}
