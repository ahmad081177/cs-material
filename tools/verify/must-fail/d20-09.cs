// CLAIM: d20 slide 17 diagram (2) (B->A, C->A, D->B) — B b1 = new C(); C does not inherit from B (line 2)
using System;

class A { }
class B : A { }
class C : A { }
class D : B { }

class Program
{
    static void Main()
    {
        B b1 = new C();
    }
}
