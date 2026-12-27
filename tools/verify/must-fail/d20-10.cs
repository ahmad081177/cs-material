// CLAIM: d20 slide 17 diagram (3) (A->B, C->A, D->A) — A a1 = new B(); B is above A, not a kind of A (line 1)
using System;

class B { }
class A : B { }
class C : A { }
class D : A { }

class Program
{
    static void Main()
    {
        A a1 = new B();
    }
}
