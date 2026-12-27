// CLAIM: d20 HW Q6 diagram (2) (B->A, D->A, C->B) — B b1 = new D(); D does not reach B (line 1)
using System;

class A { }
class B : A { }
class D : A { }
class C : B { }

class Program
{
    static void Main()
    {
        B b1 = new D();
    }
}
