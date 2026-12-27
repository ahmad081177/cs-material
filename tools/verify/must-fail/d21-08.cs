// CLAIM: d21 HW Q5 line 6 — ef.Run(e) with E ef = new F(1): E has only Run(F), and E does not convert implicitly to F
using System;

public class E
{
    public int num;
    public E(int num)
    {
        this.num = num;
    }
    public virtual int Run(F f)
    {
        return this.num + f.num;
    }
}
public class F : E
{
    public F(int num) : base(num * 10)
    {
    }
    public int Run(E e)
    {
        return e.num - this.num;
    }
    public override int Run(F f)
    {
        return this.num * 2;
    }
}
class Program
{
    static void Main()
    {
        E e = new E(5);
        E ef = new F(1);
        Console.WriteLine(ef.Run(e));   // ERROR
    }
}
