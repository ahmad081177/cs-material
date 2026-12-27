// CLAIM: d23 slide 12 — forgetting virtual in AAA: BBB's override has no virtual method to override
using System;

public class AAA
{
    public AAA() { }
    public string Info() { return "AAA"; }
}

public class BBB : AAA
{
    public override string Info() { return "BBB"; }   // the claimed error
}

class Program
{
    static void Main()
    {
        AAA a = new BBB();
        Console.WriteLine(a.Info());
    }
}
