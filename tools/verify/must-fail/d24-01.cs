// CLAIM: d24 T2B diagram 4 (Q -> R -> P, S -> P) — Q q1 = new R(): R is not a Q (the reverse holds)
using System;

public class P { }
public class R : P { }
public class Q : R { }
public class S : P { }

class Program
{
    static void Main()
    {
        Q q1 = new R();
        Console.WriteLine(q1);
    }
}
