// CLAIM: d21 slide 25 lesson HW item 4 — a.Go(ab): A has no Go accepting an A
using System;

public class A
{
    public int num;
    public A(int num) { this.num = num; }
    public virtual int Go(B other)
    {
        return this.num + other.num;
    }
    public int Go(int k)
    {
        return this.num * k;
    }
}
public class B : A
{
    public B(int n) : base(n * 2) { }
    public int Go(A other)
    {
        return other.num - this.num;
    }
    public override int Go(B other)
    {
        return this.num * 10 + other.num;
    }
}
class Program
{
    static void Main()
    {
        A a = new A(5);
        A ab = new B(1);
        Console.WriteLine(a.Go(ab));   // ERROR
    }
}
