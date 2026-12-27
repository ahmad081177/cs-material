// CLAIM: d20 slide 19 diagram (4) (C->B, D->B, A->C) — C c2 = new B(); B is above C, not a kind of C (line 3)
using System;

class B { }
class C : B { }
class D : B { }
class A : C { }

class Program
{
    static void Main()
    {
        C c2 = new B();
    }
}
