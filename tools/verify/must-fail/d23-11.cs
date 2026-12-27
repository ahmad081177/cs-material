// CLAIM: d23 slide 23 (exam 3, error 4) — student's public int F() is not virtual, so NNN's override F() does not compile
using System;

public class MMM
{
    protected int x;
    protected static int y;
    public MMM() { }
    public MMM(int a, int b) { }
    public int F() { return 0; }              // student's mistake (fix: virtual)
    public int G(int k) { return 0; }
}

public class NNN : MMM
{
    public NNN(int a) : base(a, a) { }
    public NNN() { }
    public override int F()                   // the claimed error
    { return base.F() + x + MMM.y; }
    public bool G() { return this.G(1) > 0; }
}

class Program
{
    static void Main()
    {
        NNN n = new NNN(1);
        Console.WriteLine(n.F());
    }
}
