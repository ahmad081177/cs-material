// CLAIM: d21 HW Q3 (a) — T t2 = new S(): no implicit conversion from base S to derived T
using System;

public class S
{
    public virtual string Say()
    {
        return "S";
    }
    public string Hi(S other)
    {
        return "Hi S";
    }
}
public class T : S
{
    public override string Say()
    {
        return "T";
    }
    public string Hi(T other)
    {
        return "Hi T";
    }
}
class Program
{
    static void Main()
    {
        T t2 = new S();   // ERROR
        Console.WriteLine(t2.Say());
    }
}
