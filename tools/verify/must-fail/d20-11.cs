// CLAIM: d20 slide 19 diagram (3) (B->C, D->C, A->D) — B b1 = new D(); D does not reach B (line 2)
using System;

class C { }
class B : C { }
class D : C { }
class A : D { }

class Program
{
    static void Main()
    {
        B b1 = new D();
    }
}
