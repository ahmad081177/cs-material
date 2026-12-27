// Self-check for D21 (lesson site/lessons/ds/d21-polymorphism-trace.html + sheet site/homework/d21-homework.html).
// Run:  pwsh tools/verify/run.ps1 tools/verify/oop/d21.cs      (or all files: pwsh tools/verify/run-oop.ps1)
// Every Expect = one output line / object-table cell CLAIMED by the slide or the solution (not recomputed).
// Class code is copied as on the slide/sheet (left at column 0 inside each namespace).
// Labels: "S<n>" = slide number in the lesson, "EX1/EX2" = exam questions 1/2 (slides 16-23),
//         "HWS<n>" = homework item n on lesson slide 25, "HW<nn>" = item nn on the homework sheet.
using System;
using System.IO;

// ============================================================================
// Slide 2 classes X / Y  (reused by slides 8, 9, 13 and homework-slide item 1)
// ============================================================================
namespace D21_S02
{
public class X
{
    public int Val(int k)
    {
        return k + 1;
    }
    public virtual int Val(X o)
    {
        return 10;
    }
}
public class Y : X
{
    public int Val(Y o)
    {
        return 30;
    }
    public override int Val(X o)
    {
        return 20;
    }
}

    public static class Check
    {
        public static void S02()
        {
            X xy = new Y();
            Y y  = new Y();
            OopCheck.T.Expect("D21 S02 line 1 xy.Val(y)", () => Console.WriteLine(xy.Val(y)), "20");
            OopCheck.T.Expect("D21 S02 line 2 ((Y)xy).Val(y)", () => Console.WriteLine(((Y)xy).Val(y)), "30");
        }

        public static void S08()
        {
            X x = new X();  X xy = new Y();  Y y = new Y();
            OopCheck.T.Expect("D21 S08 x.Val(5)", () => Console.WriteLine(x.Val(5)), "6");
            OopCheck.T.Expect("D21 S08 x.Val(y)", () => Console.WriteLine(x.Val(y)), "10");
            OopCheck.T.Expect("D21 S08 xy.Val(y)", () => Console.WriteLine(xy.Val(y)), "20");
            OopCheck.T.Expect("D21 S08 y.Val(y)", () => Console.WriteLine(y.Val(y)), "30");
            OopCheck.T.Expect("D21 S08 y.Val(xy)", () => Console.WriteLine(y.Val(xy)), "20");
            OopCheck.T.Expect("D21 S08 y.Val(5)", () => Console.WriteLine(y.Val(5)), "6");
        }

        public static void S09()
        {
            X x = new X();
            OopCheck.T.Expect("D21 S09 quiz1 x.Val(new Y())", () => Console.WriteLine(x.Val(new Y())), "10");
        }

        public static void S13()
        {
            X xy = new Y();
            Y y  = new Y();
            X x  = new X();
            OopCheck.T.Expect("D21 S13 A y.Val(xy)", () => Console.WriteLine(y.Val(xy)), "20");
            OopCheck.T.Expect("D21 S13 B y.Val((Y)xy)", () => Console.WriteLine(y.Val((Y)xy)), "30");
            OopCheck.T.Expect("D21 S13 C ((Y)xy).Val(xy)", () => Console.WriteLine(((Y)xy).Val(xy)), "20");
            OopCheck.T.Expect("D21 S13 D y.Val((Y)x)", () => Console.WriteLine(y.Val((Y)x)), "EXCEPTION InvalidCastException");
        }

        public static void HWS1()
        {
            X x = new X();  X xy = new Y();
            OopCheck.T.Expect("D21 HWS1 x.Val(xy)", () => Console.WriteLine(x.Val(xy)), "10");
            OopCheck.T.Expect("D21 HWS1 xy.Val(5)", () => Console.WriteLine(xy.Val(5)), "6");
            OopCheck.T.Expect("D21 HWS1 ((Y)xy).Val(xy)", () => Console.WriteLine(((Y)xy).Val(xy)), "20");
        }
    }
}

// ============================================================================
// Slide 10: P / Q without virtual
// ============================================================================
namespace D21_S10
{
public class P
{
    public int Who(Q q)
    {
        return 1;
    }
}
public class Q : P
{
    public int Who(P p)
    {
        return 2;
    }
}

    public static class Check
    {
        public static void Run()
        {
            Q q  = new Q();
            P pq = q;
            OopCheck.T.Expect("D21 S10 line 1 q.Who(q)", () => Console.WriteLine(q.Who(q)), "2");
            OopCheck.T.Expect("D21 S10 line 2 pq.Who(q)", () => Console.WriteLine(pq.Who(q)), "1");
        }
    }
}

// ============================================================================
// Slide 11: P / Q with virtual + override (reused by slide 12 quiz and homework-slide item 2)
// ============================================================================
namespace D21_S11
{
public class P
{
    public virtual int Who(Q q)
    {
        return 1;
    }
}
public class Q : P
{
    public int Who(P p)
    {
        return 2;
    }
    public override int Who(Q q)
    {
        return 3;
    }
}

    public static class Check
    {
        public static void Run()
        {
            Q q = new Q();  P pq = q;
            OopCheck.T.Expect("D21 S11 q.Who(q)", () => Console.WriteLine(q.Who(q)), "2");
            OopCheck.T.Expect("D21 S11 pq.Who(q)", () => Console.WriteLine(pq.Who(q)), "3");
            OopCheck.T.Expect("D21 S11 ((P)q).Who(q)", () => Console.WriteLine(((P)q).Who(q)), "3");
            // slide 12, quiz 2
            OopCheck.T.Expect("D21 S12 quiz2 pq.Who((Q)pq)", () => Console.WriteLine(pq.Who((Q)pq)), "3");
            // lesson slide 25, homework item 2 (pq.Who(pq) = compile error, see list at the end)
            OopCheck.T.Expect("D21 HWS2 q.Who(pq)", () => Console.WriteLine(q.Who(pq)), "2");
            OopCheck.T.Expect("D21 HWS2 ((P)q).Who((Q)pq)", () => Console.WriteLine(((P)q).Who((Q)pq)), "3");
        }
    }
}

// ============================================================================
// Slide 14: M / N constructors + object table
// ============================================================================
namespace D21_S14
{
public class M
{
    public int num;
    public M(int n) { this.num = Twice(n); }
    public int Twice(int k) { return k * 2; }
}
public class N : M
{
    public N(int n) : base(n + 1)
    {
        this.num = this.num + Twice(1);
    }
}

    public static class Check
    {
        public static void Run()
        {
            M m  = new M(3);
            M mn = new N(3);
            N n2 = new N(0);
            OopCheck.T.Expect("D21 S14 table m.num", () => Console.WriteLine(m.num), "6");
            OopCheck.T.Expect("D21 S14 table mn.num", () => Console.WriteLine(mn.num), "10");
            OopCheck.T.Expect("D21 S14 table n2.num", () => Console.WriteLine(n2.num), "4");
        }
    }
}

// ============================================================================
// Exam question 1 (slides 16-19) + homework-slide item 3
// ============================================================================
namespace D21_EX1
{
public class A
{
    public int num;
    public A() { this.num = 3; }
    public A(int num) { this.num = num; }
    public int Calc(int x)
    {
        return x + this.num;
    }
    public virtual int Calc(A other)
    {
        return this.num * other.num;
    }
}
public class B : A
{
    public B(int n) : base(n)
    {
        this.num = Calc(n);
    }
    public override int Calc(A other)
    {
        return this.num - other.num;
    }
}
public class C : B
{
    public C(int k) : base(k)
    {
        this.num = this.num + 10;
    }
    public int Calc(B other)
    {
        return this.num + 100;
    }
}

    public static class Check
    {
        public static void Run()
        {
            A a  = new A();
            A ab = new B(2);
            B b  = new B(5);
            A ac = new C(1);
            C c  = new C(3);
            OopCheck.T.Expect("D21 EX1 table a.num", () => Console.WriteLine(a.num), "3");
            OopCheck.T.Expect("D21 EX1 table ab.num", () => Console.WriteLine(ab.num), "4");
            OopCheck.T.Expect("D21 EX1 table b.num", () => Console.WriteLine(b.num), "10");
            OopCheck.T.Expect("D21 EX1 table ac.num", () => Console.WriteLine(ac.num), "12");
            OopCheck.T.Expect("D21 EX1 table c.num", () => Console.WriteLine(c.num), "16");

            OopCheck.T.Expect("D21 EX1 line 1 a.Calc(4)", () => Console.WriteLine(a.Calc(4)), "7");
            OopCheck.T.Expect("D21 EX1 line 2 a.Calc(b)", () => Console.WriteLine(a.Calc(b)), "30");
            OopCheck.T.Expect("D21 EX1 line 3 ab.Calc(a)", () => Console.WriteLine(ab.Calc(a)), "1");
            OopCheck.T.Expect("D21 EX1 line 4 b.Calc(ac)", () => Console.WriteLine(b.Calc(ac)), "-2");
            OopCheck.T.Expect("D21 EX1 line 5 ac.Calc(c)", () => Console.WriteLine(ac.Calc(c)), "-4");
            OopCheck.T.Expect("D21 EX1 line 6 c.Calc(ab)", () => Console.WriteLine(c.Calc(ab)), "12");
            OopCheck.T.Expect("D21 EX1 line 7 c.Calc((B)ab)", () => Console.WriteLine(c.Calc((B)ab)), "116");
            OopCheck.T.Expect("D21 EX1 line 8 ((C)ac).Calc(b)", () => Console.WriteLine(((C)ac).Calc(b)), "112");

            // lesson slide 25, homework item 3
            OopCheck.T.Expect("D21 HWS3 b.Calc(7)", () => Console.WriteLine(b.Calc(7)), "17");
            OopCheck.T.Expect("D21 HWS3 ab.Calc(ab)", () => Console.WriteLine(ab.Calc(ab)), "0");
            OopCheck.T.Expect("D21 HWS3 c.Calc(c)", () => Console.WriteLine(c.Calc(c)), "116");
            B t = new C(5);
            OopCheck.T.Expect("D21 HWS3 table t.num (B t = new C(5))", () => Console.WriteLine(t.num), "20");
        }
    }
}

// ============================================================================
// Exam question 2 (slides 20-23) + homework-slide item 4
// ============================================================================
namespace D21_EX2
{
public class A
{
    public int num;
    public A(int num) { this.num = num; }
    public virtual int Go(B other)
    {
        return this.num + other.num;
    }
    public int Go(int k)
    {
        return this.num * k;
    }
}
public class B : A
{
    public B(int n) : base(n * 2) { }
    public int Go(A other)
    {
        return other.num - this.num;
    }
    public override int Go(B other)
    {
        return this.num * 10 + other.num;
    }
}
public class C : B
{
    public C(int n) : base(n)
    {
        this.num = Go(n) + 1;
    }
    public override int Go(B other)
    {
        return this.num;
    }
}

    public static class Check
    {
        public static void Run()
        {
            A a  = new A(5);
            B b  = new B(3);
            A ab = new B(1);
            B bc = new C(1);
            C c  = new C(2);
            OopCheck.T.Expect("D21 EX2 table a.num", () => Console.WriteLine(a.num), "5");
            OopCheck.T.Expect("D21 EX2 table b.num", () => Console.WriteLine(b.num), "6");
            OopCheck.T.Expect("D21 EX2 table ab.num", () => Console.WriteLine(ab.num), "2");
            OopCheck.T.Expect("D21 EX2 table bc.num", () => Console.WriteLine(bc.num), "3");
            OopCheck.T.Expect("D21 EX2 table c.num", () => Console.WriteLine(c.num), "9");

            OopCheck.T.Expect("D21 EX2 line 1 a.Go(b)", () => Console.WriteLine(a.Go(b)), "11");
            OopCheck.T.Expect("D21 EX2 line 2 b.Go(c)", () => Console.WriteLine(b.Go(c)), "3");
            OopCheck.T.Expect("D21 EX2 line 3 ab.Go(b)", () => Console.WriteLine(ab.Go(b)), "26");
            OopCheck.T.Expect("D21 EX2 line 4 ab.Go((B)ab)", () => Console.WriteLine(ab.Go((B)ab)), "22");
            OopCheck.T.Expect("D21 EX2 line 5 ((B)ab).Go(b)", () => Console.WriteLine(((B)ab).Go(b)), "4");
            OopCheck.T.Expect("D21 EX2 line 6 bc.Go(c)", () => Console.WriteLine(bc.Go(c)), "6");
            OopCheck.T.Expect("D21 EX2 line 7 bc.Go(4)", () => Console.WriteLine(bc.Go(4)), "12");
            OopCheck.T.Expect("D21 EX2 line 8 ((A)c).Go(bc)", () => Console.WriteLine(((A)c).Go(bc)), "9");

            // lesson slide 25, homework item 4 (a.Go(ab) = compile error, see list at the end)
            OopCheck.T.Expect("D21 HWS4 c.Go(b)", () => Console.WriteLine(c.Go(b)), "-3");
            OopCheck.T.Expect("D21 HWS4 c.Go(2)", () => Console.WriteLine(c.Go(2)), "18");
            OopCheck.T.Expect("D21 HWS4 a.Go((B)ab)", () => Console.WriteLine(a.Go((B)ab)), "7");
        }
    }
}

// ============================================================================
// Homework-slide item 5 (challenge): exam question 2 classes with Go(A) REMOVED from B
// (the only change, as stated on slide 25).
// ============================================================================
namespace D21_EX2_HWS5
{
public class A
{
    public int num;
    public A(int num) { this.num = num; }
    public virtual int Go(B other)
    {
        return this.num + other.num;
    }
    public int Go(int k)
    {
        return this.num * k;
    }
}
public class B : A
{
    public B(int n) : base(n * 2) { }
    public override int Go(B other)
    {
        return this.num * 10 + other.num;
    }
}
public class C : B
{
    public C(int n) : base(n)
    {
        this.num = Go(n) + 1;
    }
    public override int Go(B other)
    {
        return this.num;
    }
}

    public static class Check
    {
        public static void Run()
        {
            A a  = new A(5);
            B b  = new B(3);
            A ab = new B(1);
            B bc = new C(1);
            C c  = new C(2);
            OopCheck.T.Expect("D21 HWS5 (no B.Go(A)) line 2 b.Go(c)", () => Console.WriteLine(b.Go(c)), "69");
            OopCheck.T.Expect("D21 HWS5 (no B.Go(A)) line 5 ((B)ab).Go(b)", () => Console.WriteLine(((B)ab).Go(b)), "26");
            OopCheck.T.Expect("D21 HWS5 (no B.Go(A)) line 6 bc.Go(c)", () => Console.WriteLine(bc.Go(c)), "3");
        }
    }
}

// ============================================================================
// Homework sheet Q1: K / L
// ============================================================================
namespace D21_HW01
{
public class K
{
    public virtual int F(int x)
    {
        return x + 1;
    }
    public int G(K k)
    {
        return 1;
    }
}
public class L : K
{
    public override int F(int x)
    {
        return x * 2;
    }
    public int F(string s)
    {
        return s.Length;
    }
    public int G(L l)
    {
        return 2;
    }
}

    public static class Check
    {
        public static void Run()
        {
            K r = new L();
            L m = new L();
            OopCheck.T.Expect("D21 HW01 line 1 r.F(5)", () => Console.WriteLine(r.F(5)), "10");
            OopCheck.T.Expect("D21 HW01 line 3 m.F(\"abc\")", () => Console.WriteLine(m.F("abc")), "3");
            OopCheck.T.Expect("D21 HW01 line 4 m.F(5)", () => Console.WriteLine(m.F(5)), "10");
        }
    }
}

// ============================================================================
// Homework sheet Q2 + Q3: S / T   (class T here is D21_HW02.T, not OopCheck.T)
// ============================================================================
namespace D21_HW02
{
public class S
{
    public virtual string Say()
    {
        return "S";
    }
    public string Hi(S other)
    {
        return "Hi S";
    }
}
public class T : S
{
    public override string Say()
    {
        return "T";
    }
    public string Hi(T other)
    {
        return "Hi T";
    }
}

    public static class Check
    {
        public static void Run()
        {
            S s  = new S();
            S st = new T();
            T t  = new T();
            OopCheck.T.Expect("D21 HW02 line 1 s.Say()", () => Console.WriteLine(s.Say()), "S");
            OopCheck.T.Expect("D21 HW02 line 2 st.Say()", () => Console.WriteLine(st.Say()), "T");
            OopCheck.T.Expect("D21 HW02 line 3 st.Hi(t)", () => Console.WriteLine(st.Hi(t)), "Hi S");
            OopCheck.T.Expect("D21 HW02 line 4 t.Hi(t)", () => Console.WriteLine(t.Hi(t)), "Hi T");
            OopCheck.T.Expect("D21 HW02 line 5 t.Hi(st)", () => Console.WriteLine(t.Hi(st)), "Hi S");
            OopCheck.T.Expect("D21 HW02 line 6 ((T)st).Hi(t)", () => Console.WriteLine(((T)st).Hi(t)), "Hi T");

            // Q3 ((a) and (e) are compile errors, see list at the end)
            OopCheck.T.Expect("D21 HW03 (b) st.Hi(st)", () => Console.WriteLine(st.Hi(st)), "Hi S");
            OopCheck.T.Expect("D21 HW03 (c) t.Hi(new S())", () => Console.WriteLine(t.Hi(new S())), "Hi S");
            OopCheck.T.Expect("D21 HW03 (d) T t3 = (T)s;", () => { T t3 = (T)s; }, "EXCEPTION InvalidCastException");
            OopCheck.T.Expect("D21 HW03 (f) S s6 = t; s6.Say()", () => { S s6 = t;  Console.WriteLine(s6.Say()); }, "T");
        }
    }
}

// ============================================================================
// Homework sheet Q4 + Q8 + Q10: A / B / C (Mix)
// ============================================================================
namespace D21_HW04
{
public class A
{
    public int num;
    public A(int n)
    {
        this.num = n;
    }
    public int Mix(int k)
    {
        return this.num + k;
    }
    public virtual int Mix(A other)
    {
        return this.num - other.num;
    }
}
public class B : A
{
    public B(int n) : base(n + 2)
    {
    }
    public override int Mix(A other)
    {
        return this.num * other.num;
    }
}
public class C : B
{
    public C(int n) : base(n)
    {
        this.num = Mix(n);
    }
    public int Mix(C other)
    {
        return 100 + other.num;
    }
}

    public static class Check
    {
        public static void Run()
        {
            A a  = new A(4);
            A ab = new B(1);
            B b  = new B(3);
            A ac = new C(2);
            C c  = new C(1);
            OopCheck.T.Expect("D21 HW04 table a.num", () => Console.WriteLine(a.num), "4");
            OopCheck.T.Expect("D21 HW04 table ab.num", () => Console.WriteLine(ab.num), "3");
            OopCheck.T.Expect("D21 HW04 table b.num", () => Console.WriteLine(b.num), "5");
            OopCheck.T.Expect("D21 HW04 table ac.num", () => Console.WriteLine(ac.num), "6");
            OopCheck.T.Expect("D21 HW04 table c.num", () => Console.WriteLine(c.num), "4");

            OopCheck.T.Expect("D21 HW04 line 1 a.Mix(b)", () => Console.WriteLine(a.Mix(b)), "-1");
            OopCheck.T.Expect("D21 HW04 line 2 ab.Mix(a)", () => Console.WriteLine(ab.Mix(a)), "12");
            OopCheck.T.Expect("D21 HW04 line 3 b.Mix(10)", () => Console.WriteLine(b.Mix(10)), "15");
            OopCheck.T.Expect("D21 HW04 line 4 ac.Mix(c)", () => Console.WriteLine(ac.Mix(c)), "24");
            OopCheck.T.Expect("D21 HW04 line 5 c.Mix(c)", () => Console.WriteLine(c.Mix(c)), "104");

            // Q8
            OopCheck.T.Expect("D21 HW08 line 6 c.Mix(b)", () => Console.WriteLine(c.Mix(b)), "20");
            OopCheck.T.Expect("D21 HW08 line 7 c.Mix((C)ac)", () => Console.WriteLine(c.Mix((C)ac)), "106");
            OopCheck.T.Expect("D21 HW08 line 8 ac.Mix((C)ac)", () => Console.WriteLine(ac.Mix((C)ac)), "36");
            OopCheck.T.Expect("D21 HW08 line 9 ((B)ac).Mix(c)", () => Console.WriteLine(((B)ac).Mix(c)), "24");
            OopCheck.T.Expect("D21 HW08 line 10 ab.Mix((C)ab)", () => Console.WriteLine(ab.Mix((C)ab)), "EXCEPTION InvalidCastException");

            // Q10 (every concrete line in the solution)
            OopCheck.T.Expect("D21 HW10 (a) a.Mix(ac)", () => Console.WriteLine(a.Mix(ac)), "-2");
            OopCheck.T.Expect("D21 HW10 (b) ab.Mix(ab)", () => Console.WriteLine(ab.Mix(ab)), "9");
            OopCheck.T.Expect("D21 HW10 (c) ac.Mix(c)", () => Console.WriteLine(ac.Mix(c)), "24");
            OopCheck.T.Expect("D21 HW10 (c) c.Mix(ac)", () => Console.WriteLine(c.Mix(ac)), "24");
            OopCheck.T.Expect("D21 HW10 (c) ((C)ac).Mix(c)", () => Console.WriteLine(((C)ac).Mix(c)), "104");
            OopCheck.T.Expect("D21 HW10 (c) c.Mix((C)ac)", () => Console.WriteLine(c.Mix((C)ac)), "106");
            OopCheck.T.Expect("D21 HW10 (d) (C)b compiles but throws", () => { C cb = (C)b; }, "EXCEPTION InvalidCastException");
        }
    }
}

// ============================================================================
// Homework sheet Q5 + Q7: E / F
// ============================================================================
namespace D21_HW05
{
public class E
{
    public int num;
    public E(int num)
    {
        this.num = num;
    }
    public virtual int Run(F f)
    {
        return this.num + f.num;
    }
}
public class F : E
{
    public F(int num) : base(num * 10)
    {
    }
    public int Run(E e)
    {
        return e.num - this.num;
    }
    public override int Run(F f)
    {
        return this.num * 2;
    }
}

    public static class Check
    {
        public static void Run()
        {
            E e  = new E(5);
            E ef = new F(1);
            F f  = new F(2);
            OopCheck.T.Expect("D21 HW05 table e.num", () => Console.WriteLine(e.num), "5");
            OopCheck.T.Expect("D21 HW05 table ef.num", () => Console.WriteLine(ef.num), "10");
            OopCheck.T.Expect("D21 HW05 table f.num", () => Console.WriteLine(f.num), "20");

            OopCheck.T.Expect("D21 HW05 line 1 e.Run(f)", () => Console.WriteLine(e.Run(f)), "25");
            OopCheck.T.Expect("D21 HW05 line 2 ef.Run(f)", () => Console.WriteLine(ef.Run(f)), "20");
            OopCheck.T.Expect("D21 HW05 line 3 f.Run(f)", () => Console.WriteLine(f.Run(f)), "0");
            OopCheck.T.Expect("D21 HW05 line 4 f.Run(ef)", () => Console.WriteLine(f.Run(ef)), "-10");
            OopCheck.T.Expect("D21 HW05 line 5 ((E)f).Run(f)", () => Console.WriteLine(((E)f).Run(f)), "40");

            // Q7
            OopCheck.T.Expect("D21 HW07 (a) ((E)f).Run(f)", () => Console.WriteLine(((E)f).Run(f)), "40");
            OopCheck.T.Expect("D21 HW07 (b) ((F)ef).Run(e)", () => Console.WriteLine(((F)ef).Run(e)), "-5");
            OopCheck.T.Expect("D21 HW07 (b-alt) ((F)ef).Run(ef)", () => Console.WriteLine(((F)ef).Run(ef)), "0");
            OopCheck.T.Expect("D21 HW07 (c) e.Run((F)ef)", () => Console.WriteLine(e.Run((F)ef)), "15");
            OopCheck.T.Expect("D21 HW07 (d) f.Run((F)e)", () => Console.WriteLine(f.Run((F)e)), "EXCEPTION InvalidCastException");
        }
    }
}

// ============================================================================
// Homework sheet Q5 (b): E / F with Run(E) REMOVED from F (the only change stated in the question)
// ============================================================================
namespace D21_HW05_NoRunE
{
public class E
{
    public int num;
    public E(int num)
    {
        this.num = num;
    }
    public virtual int Run(F f)
    {
        return this.num + f.num;
    }
}
public class F : E
{
    public F(int num) : base(num * 10)
    {
    }
    public override int Run(F f)
    {
        return this.num * 2;
    }
}

    public static class Check
    {
        public static void Run()
        {
            E e  = new E(5);
            E ef = new F(1);
            F f  = new F(2);
            OopCheck.T.Expect("D21 HW05 (b) without F.Run(E): line 3 f.Run(f)", () => Console.WriteLine(f.Run(f)), "40");
        }
    }
}

// ============================================================================
// Homework sheet Q6: Shape / Ring / Dot  (static counter: Run() must execute exactly once)
// ============================================================================
namespace D21_HW06
{
public class Shape
{
    protected static int made = 0;
    protected int id;
    public Shape()
    {
        made++;
        this.id = made;
    }
    public virtual string Name()
    {
        return "Shape";
    }
    public override string ToString()
    {
        return Name() + id;
    }
}
public class Ring : Shape
{
    public override string Name()
    {
        return "Ring";
    }
}
public class Dot : Shape
{
    public Dot() : base()
    {
        this.id = this.id * 10;
    }
    public string Name(int k)
    {
        return "Dot" + k;
    }
}

    public static class Check
    {
        public static void Run()
        {
            Shape[] arr = new Shape[4];
            arr[0] = new Ring();
            arr[1] = new Dot();
            arr[2] = new Shape();
            arr[3] = new Dot();
            // for (int i = 0; i < arr.Length; i++) Console.WriteLine(arr[i]);  -> one Expect per iteration
            OopCheck.T.Expect("D21 HW06 loop i=0 Console.WriteLine(arr[0])", () => Console.WriteLine(arr[0]), "Ring1");
            OopCheck.T.Expect("D21 HW06 loop i=1 Console.WriteLine(arr[1])", () => Console.WriteLine(arr[1]), "Shape20");
            OopCheck.T.Expect("D21 HW06 loop i=2 Console.WriteLine(arr[2])", () => Console.WriteLine(arr[2]), "Shape3");
            OopCheck.T.Expect("D21 HW06 loop i=3 Console.WriteLine(arr[3])", () => Console.WriteLine(arr[3]), "Shape40");
            Dot d = (Dot)arr[1];
            OopCheck.T.Expect("D21 HW06 d.Name(7)", () => Console.WriteLine(d.Name(7)), "Dot7");
            OopCheck.T.Expect("D21 HW06 d.Name()", () => Console.WriteLine(d.Name()), "Shape");
        }
    }
}

// ============================================================================
// Homework sheet Q9: G / H (virtual call inside base constructor)
// ============================================================================
namespace D21_HW09
{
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

    public static class Check
    {
        public static void Run()
        {
            G g  = new G(3);
            G gh = new H(1);
            H h  = new H(0);
            OopCheck.T.Expect("D21 HW09 table g.num", () => Console.WriteLine(g.num), "4");
            OopCheck.T.Expect("D21 HW09 table gh.num", () => Console.WriteLine(gh.num), "112");
            OopCheck.T.Expect("D21 HW09 table h.num", () => Console.WriteLine(h.num), "10");

            OopCheck.T.Expect("D21 HW09 line 1 g.Bonus()", () => Console.WriteLine(g.Bonus()), "1");
            OopCheck.T.Expect("D21 HW09 line 2 gh.Bonus()", () => Console.WriteLine(gh.Bonus()), "10");
            OopCheck.T.Expect("D21 HW09 line 3 ((H)gh).Bonus(3)", () => Console.WriteLine(((H)gh).Bonus(3)), "300");
            OopCheck.T.Expect("D21 HW09 line 4 h.Bonus()", () => Console.WriteLine(h.Bonus()), "10");
        }
    }
}

// ============================================================================
// Test harness
// ============================================================================
namespace OopCheck
{
    public static class T
    {
        public static int Passed = 0;
        public static int Failed = 0;

        public static void Expect(string label, Action run, string expected)
        {
            TextWriter old = Console.Out;
            StringWriter sw = new StringWriter();
            Console.SetOut(sw);
            try
            {
                run();
            }
            catch (Exception e)
            {
                sw.WriteLine("EXCEPTION " + e.GetType().Name);
            }
            finally
            {
                Console.SetOut(old);
            }
            string actual = Norm(sw.ToString());
            string exp = Norm(expected);
            if (actual == exp)
            {
                Passed++;
                Console.WriteLine("PASS " + label);
            }
            else
            {
                Failed++;
                Console.WriteLine("FAIL " + label + "\n  expected: " + Show(exp) + "\n  actual:   " + Show(actual));
            }
        }

        // Runs one example block; an exception OUTSIDE an Expect (e.g. in a constructor during setup) is reported as a FAIL.
        public static void Section(string label, Action body)
        {
            try
            {
                body();
            }
            catch (Exception e)
            {
                Failed++;
                Console.WriteLine("FAIL " + label + " (setup threw EXCEPTION " + e.GetType().Name + ": " + e.Message + ")");
            }
        }

        private static string Norm(string s)
        {
            return s.Replace("\r\n", "\n").TrimEnd();
        }

        private static string Show(string s)
        {
            return s.Replace("\n", "\u23CE");
        }
    }

    public static class Program
    {
        static void Main()
        {
            // lesson
            T.Section("D21 S02", D21_S02.Check.S02);
            T.Section("D21 S08", D21_S02.Check.S08);
            T.Section("D21 S09", D21_S02.Check.S09);
            T.Section("D21 S13", D21_S02.Check.S13);
            T.Section("D21 HWS1", D21_S02.Check.HWS1);
            T.Section("D21 S10", D21_S10.Check.Run);
            T.Section("D21 S11/S12/HWS2", D21_S11.Check.Run);
            T.Section("D21 S14", D21_S14.Check.Run);
            T.Section("D21 EX1/HWS3", D21_EX1.Check.Run);
            T.Section("D21 EX2/HWS4", D21_EX2.Check.Run);
            T.Section("D21 HWS5", D21_EX2_HWS5.Check.Run);
            // homework sheet
            T.Section("D21 HW01", D21_HW01.Check.Run);
            T.Section("D21 HW02/HW03", D21_HW02.Check.Run);
            T.Section("D21 HW04/HW08/HW10", D21_HW04.Check.Run);
            T.Section("D21 HW05/HW07", D21_HW05.Check.Run);
            T.Section("D21 HW05 (b)", D21_HW05_NoRunE.Check.Run);
            T.Section("D21 HW06", D21_HW06.Check.Run);
            T.Section("D21 HW09", D21_HW09.Check.Run);

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("SUMMARY d21.cs: " + T.Passed + " passed, " + T.Failed + " failed (expected 125 checks)");
        }
    }
}

// ============================================================================
// COMPILE-ERROR CLAIMS (check manually): each line below should NOT compile when added to the matching Check.Run.
// COMPILE-ERROR CLAIMS (check manually): D21 S12 quiz2 (note)   pq.Who(pq)          [D21_S11]  — P has no method accepting a P (only Who(Q)).
// COMPILE-ERROR CLAIMS (check manually): D21 HWS2 item 2        pq.Who(pq)          [D21_S11]  — P knows only Who(Q).
// COMPILE-ERROR CLAIMS (check manually): D21 EX2 line 4 (note)  ab.Go(ab)           [D21_EX2]  — "without the cast: compile error" (A has Go(B)/Go(int), arg type A).
// COMPILE-ERROR CLAIMS (check manually): D21 HWS4 item 4        a.Go(ab)            [D21_EX2]  — A has no Go accepting an A.
// COMPILE-ERROR CLAIMS (check manually): D21 HW01 line 2        r.F("abc")          [D21_HW01] — reference type K has no F(string).
// COMPILE-ERROR CLAIMS (check manually): D21 HW03 (a)           T t2 = new S();     [D21_HW02] — no implicit conversion from base S to derived T.
// COMPILE-ERROR CLAIMS (check manually): D21 HW03 (e)           st.Say(1)           [D21_HW02] — S has no Say(int).
// COMPILE-ERROR CLAIMS (check manually): D21 HW05 line 6        ef.Run(e)           [D21_HW05] — E has only Run(F); E does not convert implicitly to F.
// COMPILE-ERROR CLAIMS (check manually): D21 HW09 line 5        gh.Bonus(3)         [D21_HW09] — reference type G does not know Bonus(int).
//
// NOT CHECKED (no concrete runnable line / no claimed output):
//   D21 S14 last bullet ("if Twice were virtual ...") — hypothetical, no code.
//   D21 HW01 (a), HW05 (b) explanation, HW08 (b), HW10 (d) "105 is impossible" — reasoning only; the concrete (C)b cast in HW10 (d) IS checked.
//   D21 S09 / S12 quiz wrong options — not claims.
// SKIPPED: none (every runnable example compiled as shown; HWS5 and HW05 (b) use the class code with exactly the one method the question says to delete removed).
