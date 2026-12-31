using System;
public class Parent
{
    public int n = 2;
    public virtual int Get() { return n; }
}
public class Child : Parent
{
    public new int n = 5;
    public override int Get() { return n; }
}
public class Child2 : Parent
{
    public new int n = 5;
    public override int Get() { return n + base.n; }
}
public class P
{
    static void Main()
    {
        Parent p = new Child();
        Child c = (Child)p;
        Console.WriteLine(p.n + " " + c.n + " " + p.Get() + " " + c.Get());
        p.n = 9;
        Console.WriteLine(p.n + " " + c.n + " " + p.Get() + " " + c.Get());
        Parent q = new Child2();
        q.n = 9;
        Console.WriteLine(q.n + " " + q.Get());
    }
}
