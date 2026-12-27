// CLAIM: d21 slide 12 quiz 2 (note) — pq.Who(pq) with P pq: P has no method accepting a P (only Who(Q))
using System;

public class P
{
    public virtual int Who(Q q)
    {
        return 1;
    }
}
public class Q : P
{
    public int Who(P p)
    {
        return 2;
    }
    public override int Who(Q q)
    {
        return 3;
    }
}
class Program
{
    static void Main()
    {
        Q q = new Q();
        P pq = q;
        Console.WriteLine(pq.Who(pq));   // ERROR
    }
}
