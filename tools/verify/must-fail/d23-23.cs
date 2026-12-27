// CLAIM: d23 HW Q9 (d) — if rate were private in BBB, CCC (which uses rate by name) would not compile
using System;

public class AAA
{
    protected int id;
    protected static string prefix = "p";
    public AAA(int a, string s) { }
    public virtual int Score() { return 0; }
    public string Tag(int n) { return ""; }
    public bool Extra(double r) { return false; }
}

public class BBB : AAA
{
    private double rate;                                // (d) private instead of protected
    public BBB(int x) : base(x, "b")
    {
        rate = 1;
    }
}

public class CCC : BBB
{
    public CCC() : base(4)
    {
    }
    public override int Score()
    {
        return base.Score() + id + (int)rate;           // the claimed error (rate)
    }
    public string Show()
    {
        string t = Tag(AAA.prefix.Length);
        if (Extra(1.0))
            return t;
        return "";
    }
}

class Program
{
    static void Main()
    {
        CCC c = new CCC();
        Console.WriteLine(c.Score());
    }
}
