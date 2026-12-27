// CLAIM: moop-2 Q10c solution note — Info in Device must be virtual: with "public string Info()" (not virtual) the "override" in Speaker is a compile error
using System;
using System.IO;

namespace MOOP2_MF5
{
public class Device
{
    private string name;
    protected int battery;
    protected static int made = 0;

    public Device(string name)
    {
        this.name = name;
        this.battery = 0;
    }
    public string Info()
    {
        return this.name + " [" + this.battery + "%]";
    }
    protected int Usage(int minutes)
    {
        return minutes * 2;
    }
    public static int GetMade()
    {
        return made;
    }
}

public class Speaker : Device
{
    private int volume;
    public Speaker(string name, int volume) : base(name)
    {
        this.volume = volume;
        this.battery = 100;
        made++;
    }
    public override string Info()
    {
        return base.Info() + ", volume " + this.volume;
    }
    public int Play(int minutes)
    {
        this.battery = this.battery - Usage(minutes);
        return this.battery;
    }
}

    public static class Program
    {
        public static void Main(string[] args)
        {
            Speaker sp = new Speaker("Mini", 7);
            Console.WriteLine(sp.Info());
        }
    }
}
