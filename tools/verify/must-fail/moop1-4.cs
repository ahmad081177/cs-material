// CLAIM: moop-1 Q12 line 7 — Console.WriteLine(k2.Twice()); reference type K has no method Twice (only M has it)
using System;
using System.IO;

namespace MOOP1_MF4
{
public class K
{
    public int num;
    protected static int count = 0;
    public K()
    {
        count++;
        this.num = count * 10;
        Console.WriteLine("K() num=" + this.num);
    }
    public K(int n)
    {
        count++;
        this.num = n;
        Console.WriteLine("K(int) num=" + this.num);
    }
    public virtual int Get()
    {
        return this.num;
    }
    public int Act(K other)
    {
        return this.Get() + other.Get();
    }
    public virtual int Act(int k)
    {
        return this.num * k;
    }
}
public class L : K
{
    public L() : base(3)
    {
        this.num = this.num + count;
        Console.WriteLine("L() num=" + this.num);
    }
    public L(int n) : base()
    {
        this.num = this.num + n;
    }
    public override int Get()
    {
        return this.num + 1;
    }
    public int Act(L other)
    {
        return other.num - this.num;
    }
}
public class M : L
{
    public M() : base(5)
    {
        Console.WriteLine("M() num=" + this.num);
    }
    public override int Act(int k)
    {
        return base.Act(k) + 1;
    }
    public int Twice()
    {
        return this.Get() * 2;
    }
}
public class N : K
{
    public N() : base(7)
    {
    }
    public override int Get()
    {
        return -this.num;
    }
}

    public static class Program
    {
        public static void Main(string[] args)
        {
            K k1 = new K();
            K k2 = new L();
            L l1 = new M();
            K k3 = new N();
            K k4 = new M();
            L l2 = new L(4);
            Console.WriteLine(k2.Twice());
        }
    }
}
