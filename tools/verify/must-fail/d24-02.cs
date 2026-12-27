// CLAIM: d24 T2B diagram 6 (R -> P -> Q, S -> Q) — P p1 = new Q(): Q is the base of P, not a P
using System;

public class Q { }
public class P : Q { }
public class R : P { }
public class S : Q { }

class Program
{
    static void Main()
    {
        P p1 = new Q();
        Console.WriteLine(p1);
    }
}
