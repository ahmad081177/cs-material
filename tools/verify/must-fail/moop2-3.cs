// CLAIM: moop-2 Q12 line 7 — Console.WriteLine(r2.Who(r1)); reference type R has only Who(S), and an R does not convert implicitly to S
using System;
using System.IO;

namespace MOOP2_MF3
{
public class R
{
    protected int val;
    private static int total = 0;
    public R(int v)
    {
        this.val = v;
        total = total + v;
        Console.WriteLine("R " + total);
    }
    public int GetVal()
    {
        return this.val;
    }
    public virtual int Calc(int k)
    {
        return this.val + k;
    }
    public virtual string Who(S s)
    {
        return "R-S";
    }
    public override string ToString()
    {
        return "R" + this.val;
    }
}
public class U : R
{
    public U() : base(10)
    {
        Console.WriteLine("U " + this.Calc(1));
    }
    public override int Calc(int k)
    {
        return this.val - k;
    }
}
public class S : R
{
    public S(int v) : base(v * 2)
    {
    }
    public string Who(R r)
    {
        return "S-R";
    }
    public override string Who(S s)
    {
        return "S-S";
    }
    public override int Calc(int k)
    {
        return base.Calc(k) * 2;
    }
}
public class T : S
{
    public T() : base(3)
    {
        this.val = this.val + 1;
    }
    public override string ToString()
    {
        return "T" + base.ToString();
    }
    public override string Who(S s)
    {
        return "T-S";
    }
}

    public static class Program
    {
        public static void Main(string[] args)
        {
            R r1 = new R(4);
            R r2 = new S(1);
            S s1 = new T();
            R r3 = new T();
            R r4 = new U();
            S s2 = new S(5);
            Console.WriteLine(r2.Who(r1));
        }
    }
}
