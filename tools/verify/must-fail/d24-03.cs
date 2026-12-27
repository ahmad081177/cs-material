// CLAIM: d24 T2B diagram 6 (R -> P -> Q, S -> Q) — P p2 = new S(): S inherits from Q only, it is not a P
using System;

public class Q { }
public class P : Q { }
public class R : P { }
public class S : Q { }

class Program
{
    static void Main()
    {
        P p2 = new S();
        Console.WriteLine(p2);
    }
}
