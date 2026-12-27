// CLAIM: d23 slide 12 — protected virtual in AAA vs public override in BBB: override must keep the same access modifier
using System;

public class AAA
{
    public AAA() { }
    protected virtual string Info() { return "AAA"; }
}

public class BBB : AAA
{
    public override string Info() { return "BBB"; }   // the claimed error
}

class Program
{
    static void Main()
    {
        BBB b = new BBB();
        Console.WriteLine(b.Info());
    }
}
