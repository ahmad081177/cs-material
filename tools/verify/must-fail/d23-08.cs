// CLAIM: d23 slide 23 (exam 3, error 1) — student's private int x in MMM, but NNN uses x by name: not accessible
using System;

public class MMM
{
    private int x;                            // student's mistake (fix: protected)
    protected static int y;
    public MMM() { }
    public MMM(int a, int b) { x = a; }
    public virtual int F() { return 0; }
    public int G(int k) { return 0; }
}

public class NNN : MMM
{
    public NNN(int a) : base(a, a) { }
    public NNN() { }
    public override int F()
    { return base.F() + x + MMM.y; }          // the claimed error (x)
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
