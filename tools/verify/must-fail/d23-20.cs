// CLAIM: d23 HW Q7 (error 3) — student's Gadget(double speed, string kind), but Drone calls base("drone", speed): argument order/types do not match
using System;

public class Gadget
{
    protected int battery;
    protected static int windLimit;
    public Gadget() { }
    public Gadget(double speed, string kind) { }        // student's mistake (fix: (string kind, double speed))
    public virtual int Range(int h) { return 0; }
    public bool Check() { return false; }
}

public class Drone : Gadget
{
    public Drone(double speed) : base("drone", speed)   // the claimed error
    {
    }
    public override int Range(int h)
    {
        return base.Range(h) + battery;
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
