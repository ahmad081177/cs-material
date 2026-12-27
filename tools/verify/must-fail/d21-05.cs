// CLAIM: d21 HW Q1 line 2 — r.F("abc") with K r = new L(): reference type K has no F(string)
using System;

public class K
{
    public virtual int F(int x)
    {
        return x + 1;
    }
    public int G(K k)
    {
        return 1;
    }
}
public class L : K
{
    public override int F(int x)
    {
        return x * 2;
    }
    public int F(string s)
    {
        return s.Length;
    }
    public int G(L l)
    {
        return 2;
    }
}
class Program
{
    static void Main()
    {
        K r = new L();
        L m = new L();
        Console.WriteLine(r.F(5));
        Console.WriteLine(r.F("abc"));   // ERROR
    }
}
