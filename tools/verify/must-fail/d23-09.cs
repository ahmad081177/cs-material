// CLAIM: d23 slide 23 (exam 3, error 2) — student's protected int y (not static), but NNN writes MMM.y: a non-static field needs an object
using System;

public class MMM
{
    protected int x;
    protected int y;                          // student's mistake (fix: protected static)
    public MMM() { }
    public MMM(int a, int b) { }
    public virtual int F() { return 0; }
    public int G(int k) { return 0; }
}

public class NNN : MMM
{
    public NNN(int a) : base(a, a) { }
    public NNN() { }
    public override int F()
    { return base.F() + x + MMM.y; }          // the claimed error (MMM.y)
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
