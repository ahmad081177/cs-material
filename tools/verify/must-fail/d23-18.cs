// CLAIM: d23 HW Q7 (error 1) — student's private int battery in Gadget, but Drone uses battery by name: not accessible
using System;

public class Gadget
{
    private int battery;                                // student's mistake (fix: protected)
    protected static int windLimit;
    public Gadget() { }
    public Gadget(string kind, double speed) { battery = 0; }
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
        return base.Range(h) + battery;                 // the claimed error
    }
    public bool CanFly()
    {
        return Gadget.windLimit > 20 && Check();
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
