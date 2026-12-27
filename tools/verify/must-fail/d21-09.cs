// CLAIM: d21 HW Q9 line 5 — gh.Bonus(3) with G gh = new H(1): reference type G does not know Bonus(int)
using System;

public class G
{
    public int num;
    public G(int n)
    {
        this.num = n;
        this.num = this.num + Bonus();
    }
    public virtual int Bonus()
    {
        return 1;
    }
}
public class H : G
{
    public H(int n) : base(n * 2)
    {
        this.num = this.num + Bonus(n);
    }
    public override int Bonus()
    {
        return 10;
    }
    public int Bonus(int k)
    {
        return k * 100;
    }
}
class Program
{
    static void Main()
    {
        G gh = new H(1);
        Console.WriteLine(gh.Bonus(3));   // ERROR
    }
}
