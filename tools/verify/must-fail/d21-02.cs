// CLAIM: d21 slide 25 lesson HW item 2 — pq.Who(pq): reference type P knows only Who(Q)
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
        Console.WriteLine(q.Who(pq));
        Console.WriteLine(pq.Who(pq));   // ERROR
    }
}
