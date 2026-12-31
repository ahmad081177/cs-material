using System;
public class Vehicle
{
    private int number;
    private int dailyPrice;
    public Vehicle(int number, int dailyPrice) { this.number = number; this.dailyPrice = dailyPrice; }
    public int GetNumber() { return number; }
    public int GetDailyPrice() { return dailyPrice; }
    public virtual int DailyCost() { return dailyPrice; }
}
public class Bus : Vehicle
{
    private int seats;
    public Bus(int number, int dailyPrice, int seats) : base(number, dailyPrice) { this.seats = seats; }
    public int GetSeats() { return seats; }
    public override int DailyCost() { return base.DailyCost() + 5 * seats; }
}
public class Company
{
    private Vehicle[] fleet;
    public Company(Vehicle[] fleet) { this.fleet = fleet; }
    public int CountBigBuses(int limit)
    {
        int n = 0;
        for (int i = 0; i < fleet.Length; i++)
            if (fleet[i] is Bus && ((Bus)fleet[i]).GetSeats() > limit)
                n++;
        return n;
    }
    public int TotalDailyCost()
    {
        int sum = 0;
        for (int i = 0; i < fleet.Length; i++)
            sum = sum + fleet[i].DailyCost();
        return sum;
    }
}
public class P
{
    static void Main()
    {
        Vehicle[] f = { new Vehicle(1, 200), new Bus(2, 300, 40), new Bus(3, 250, 20), new Vehicle(4, 180) };
        Company c = new Company(f);
        Console.WriteLine(c.CountBigBuses(30) + " " + c.CountBigBuses(10) + " " + c.CountBigBuses(40));
        Console.WriteLine(c.TotalDailyCost());
    }
}
