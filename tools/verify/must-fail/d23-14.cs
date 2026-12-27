// CLAIM: d23 HW Q3 (b) — public Saving() { } implicitly calls Account(), which does not exist
using System;

public class Account
{
    private double balance;
    protected string owner;
    private static int opened = 0;
    public Account(string owner) { this.owner = owner; opened++; }
    public double GetBalance() { return balance; }
    public virtual string Describe() { return ""; }
}

public class Saving : Account
{
    public Saving(string o) : base(o) { }
    public Saving() { }   // (b) the claimed error
}

class Program
{
    static void Main()
    {
        Saving s = new Saving("o");
        Console.WriteLine(s.GetBalance());
    }
}
