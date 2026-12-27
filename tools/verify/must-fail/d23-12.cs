// CLAIM: d23 slide 23 (exam 3, error 5) — student's bool G(int k): NNN writes this.G(1) > 0, and > cannot compare a bool with an int
using System;

public class MMM
{
    protected int x;
    protected static int y;
    public MMM() { }
    public MMM(int a, int b) { }
    public virtual int F() { return 0; }
    public bool G(int k) { return false; }    // student's mistake (fix: int)
}

public class NNN : MMM
{
    public NNN(int a) : base(a, a) { }
    public NNN() { }
    public override int F()
    { return base.F() + x + MMM.y; }
    public bool G() { return this.G(1) > 0; } // the claimed error
}

class Program
{
    static void Main()
    {
        NNN n = new NNN(1);
        Console.WriteLine(n.F());
    }
}
