// CLAIM: d23 slide 23 (exam 3, error 3) — student's MMM has no MMM(), but NNN() implicitly calls base()
using System;

public class MMM
{
    protected int x;
    protected static int y;
    // student's mistake: public MMM() is missing
    public MMM(int a, int b) { }
    public virtual int F() { return 0; }
    public int G(int k) { return 0; }
}

public class NNN : MMM
{
    public NNN(int a) : base(a, a) { }
    public NNN() { }                          // the claimed error (implicit base())
    public override int F()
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
