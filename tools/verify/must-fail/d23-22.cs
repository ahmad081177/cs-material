// CLAIM: d23 HW Q7 (error 5) — student's public int Check(), but Drone uses Check() with &&: && needs bool operands
using System;

public class Gadget
{
    protected int battery;
    protected static int windLimit;
    public Gadget() { }
    public Gadget(string kind, double speed) { }
    public virtual int Range(int h) { return 0; }
    public int Check() { return 0; }                    // student's mistake (fix: bool)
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
