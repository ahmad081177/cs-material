// CLAIM: d23 HW Q7 (error 2) — student's protected int windLimit (not static), but Drone writes Gadget.windLimit: needs an object
using System;

public class Gadget
{
    protected int battery;
    protected int windLimit;                            // student's mistake (fix: protected static)
    public Gadget() { }
    public Gadget(string kind, double speed) { }
    public virtual int Range(int h) { return 0; }
    public bool Check() { return false; }
}

public class Drone : Gadget
{
    public Drone(double speed) : base("drone", speed)
    {
    }
    public override int Range(int h)
    {
        return base.Range(h) + battery;
    }
    public bool CanFly()
    {
        return Gadget.windLimit > 20 && Check();        // the claimed error
    }
}

class Program
{
    static void Main()
    {
        Drone d = new Drone(3.5);
        Console.WriteLine(d.CanFly());
    }
}
