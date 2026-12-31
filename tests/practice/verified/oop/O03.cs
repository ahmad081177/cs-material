using System;
public class A
{
    public virtual string Name() { return "A"; }
    public string Pick(A x) { return "base"; }
}
public class B : A
{
    public override string Name() { return "B"; }
    public string Pick(B x) { return "derived"; }
}
public class P
{
    static void Main()
    {
        A p = new B();
        B q = new B();
        Console.WriteLine(p.Name());
        Console.WriteLine(q.Pick(p));
        Console.WriteLine(q.Pick(q));
        Console.WriteLine(p.Pick(q));
        Console.WriteLine(((B)p).Pick(q));
        A s = q;
        Console.WriteLine(s.Name());
        Console.WriteLine(((B)p).Pick((A)q));
    }
}
