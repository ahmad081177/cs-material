// CLAIM: d20 HW Q6 diagram (3) (A->B, C->B, D->A) — A a1 = new B(); B is above A, not a kind of A (line 2)
using System;

class B { }
class A : B { }
class C : B { }
class D : A { }

class Program
{
    static void Main()
    {
        A a1 = new B();
    }
}
