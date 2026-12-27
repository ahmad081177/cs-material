// CLAIM: d23 HW Q7 (error 4) — student's public int Range(int h) is not virtual, so Drone's override does not compile
using System;

public class Gadget
{
    protected int battery;
    protected static int windLimit;
    public Gadget() { }
    public Gadget(string kind, double speed) { }
    public int Range(int h) { return 0; }               // student's mistake (fix: virtual)
    public bool Check() { return false; }
}

public class Drone : Gadget
{
    public Drone(double speed) : base("drone", speed)
    {
    }
    public override int Range(int h)                    // the claimed error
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
