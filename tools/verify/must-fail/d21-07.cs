// CLAIM: d21 HW Q3 (e) — st.Say(1) with S st = new T(): S has no Say(int)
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
        S st = new T();
        Console.WriteLine(st.Say(1));   // ERROR
    }
}
