// CLAIM: moop-2 Q10b invalid line 1 — c[4].Sell(); reference type Coin has no method Sell (Sell is only in RareCoin)
using System;
using System.IO;

namespace MOOP2_MF1
{
public class Coin
{
    private static int made = 0;
    protected int id;
    private int year;
    protected int value;

    public Coin(int year) : this(year, 1)
    {
    }
    public Coin(int year, int value)
    {
        made++;
        this.id = made;
        this.year = year;
        this.value = value;
    }
    public Coin(Coin other) : this(other.year, other.value)
    {
    }
    public override string ToString()
    {
        return "#" + this.id + " " + this.year + " (" + this.value + ")";
    }
    public virtual int Worth()
    {
        return this.value;
    }
}

public class RareCoin : Coin
{
    private int copies;

    public RareCoin(int year) : base(year, 100)
    {
        this.copies = 500;
    }
    public RareCoin(int year, int value) : base(year, value)
    {
        this.copies = 500;
    }
    public RareCoin(Coin other) : base(other)
    {
        this.value = this.value * 2;
        this.copies = 1;
    }
    public override string ToString()
    {
        return base.ToString() + " rare x" + this.copies;
    }
    public override int Worth()
    {
        return this.value * 3;
    }
    public void Sell()
    {
        this.copies--;
        Console.WriteLine("left " + this.copies);
    }
}

    public static class Program
    {
        public static void Main(string[] args)
        {
            Coin[] c = new Coin[6];
            c[0] = new Coin(1990);
            c[1] = new Coin(2005, 10);
            c[2] = new RareCoin(1948);
            c[3] = new Coin(c[1]);
            c[4] = new RareCoin(1967, 50);
            c[5] = new RareCoin(c[2]);
            c[4].Sell();
        }
    }
}
