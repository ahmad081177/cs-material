// CLAIM: moop-1 Q10b invalid line 2 — Lamp x = new SmartLamp(); SmartLamp has no parameterless constructor
using System;
using System.IO;

namespace MOOP1_MF2
{
public class Lamp
{
    private int watt;
    protected int hours;

    public Lamp()
    {
        this.watt = 40;
        this.hours = 0;
    }
    public Lamp(int watt)
    {
        this.watt = watt;
        this.hours = 0;
    }
    public Lamp(Lamp other)
    {
        this.watt = other.watt;
        this.hours = other.hours;
    }
    public override string ToString()
    {
        return "Lamp " + this.watt + "W " + this.hours + "h";
    }
    public void Use(int h)
    {
        this.hours = this.hours + h;
    }
}

public class SmartLamp : Lamp
{
    private int level;

    public SmartLamp(int level) : base(10)
    {
        this.level = level;
    }
    public SmartLamp(Lamp other) : base(other)
    {
        this.level = 1;
    }
    public override string ToString()
    {
        return base.ToString() + " level " + this.level;
    }
    public void Dim()
    {
        if (this.level > 1)
            this.level--;
        Console.WriteLine("level " + this.level);
    }
}

    public static class Program
    {
        public static void Main(string[] args)
        {
            Lamp[] arr = new Lamp[6];
            arr[0] = new Lamp();
            arr[1] = new Lamp(60);
            arr[2] = new Lamp(arr[1]);
            arr[3] = new SmartLamp(4);
            arr[4] = new SmartLamp(arr[0]);
            arr[5] = new SmartLamp(arr[2]);
            Lamp x = new SmartLamp();
        }
    }
}
