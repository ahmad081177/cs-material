// CLAIM: d23 HW Q3 (g) — Account.opened++ in Saving: opened is private static (static does not change the access modifier)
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
    public void Count() { Account.opened++; }   // (g) the claimed error
}

class Program
{
    static void Main()
    {
        Saving s = new Saving("o");
        s.Count();
        Console.WriteLine(s.GetBalance());
    }
}
