// Self-check for D24 (lesson site/lessons/ds/d24-oop-exam-workshop.html).
// Run:  pwsh tools/verify/run.ps1 tools/verify/oop/d24.cs      (or all files: pwsh tools/verify/run-oop.ps1)
// Every Expect = one output line / object-table cell / "runs without errors" CLAIMED by the slide (not recomputed).
// Class code is copied as on the slides (left at column 0 inside each namespace).
// Labels: T1/T2A/T2B/T2C/T3 = practice questions (slides 13-28).
using System;
using System.IO;

// ============================================================================
// T2A (slides 18-19): Plant / Tree.
// Assembled from the question skeleton (slide 18: fields + Plant.ToString) and the solution (slide 19:
// constructors + Tree.ToString), nothing else added. Static counter: Run() must execute exactly once.
// ============================================================================
namespace D24_T2A
{
public class Plant
{
    private static int total = 0;
    protected string name;
    protected int height;
public Plant() : this("Seed", 0)
{
}
public Plant(string name, int height)
{
    total++;
    this.name = name;
    this.height = height;
}
    public override string ToString()
    { return name + " " + height + " #" + total; }
}
public class Tree : Plant
{
    private int age;
public Tree(string name, int age) : base(name, age * 50)
{
    this.age = age;
}
public Tree(int age) : this("Pine", age)
{
}
public override string ToString()
{
    return base.ToString() + " age=" + age;
}
}

    public static class Check
    {
        public static void Run()
        {
            Plant p1 = new Plant();
            Plant p2 = new Plant("Rose", 30);
            OopCheck.T.Expect("D24 T2A line 1 Console.WriteLine(p1)", () => Console.WriteLine(p1), "Seed 0 #2");
            OopCheck.T.Expect("D24 T2A line 2 Console.WriteLine(p2)", () => Console.WriteLine(p2), "Rose 30 #2");
            Plant p3 = new Tree("Oak", 12);
            OopCheck.T.Expect("D24 T2A line 3 Console.WriteLine(p3)", () => Console.WriteLine(p3), "Oak 600 #3 age=12");
            Plant p4 = new Tree(5);
            OopCheck.T.Expect("D24 T2A line 4 Console.WriteLine(p4)", () => Console.WriteLine(p4), "Pine 250 #4 age=5");
            OopCheck.T.Expect("D24 T2A line 5 Console.WriteLine(p1)", () => Console.WriteLine(p1), "Seed 0 #4");
        }
    }
}

// ============================================================================
// T2B (slides 20-21): hierarchy deduction. Each "possible" diagram encoded as empty classes
// (X -> Y  ==  class X : Y). Part (1): the 4 given lines must run with no output and no exception.
// Part (2): P p5 = new R(); S s1 = (S)p5;  -> slide 21 table column "(2)".
// Diagrams 4 and 6 are claimed COMPILE ERRORS: see list at the end.
// ============================================================================
namespace D24_T2B_D1   // R -> Q -> P , S -> P
{
public class P { }
public class Q : P { }
public class R : Q { }
public class S : P { }

    public static class Check
    {
        public static void Run()
        {
            OopCheck.T.Expect("D24 T2B(1) diagram 1 possible: 4 lines run (no output)", () =>
            {
                Q q1 = new R();
                P p1 = new Q();
                P p2 = new S();
                P p3 = new R();
            }, "");
            OopCheck.T.Expect("D24 T2B(2) diagram 1: S s1 = (S)p5 fails", () =>
            {
                P p5 = new R();
                S s1 = (S)p5;
            }, "EXCEPTION InvalidCastException");
        }
    }
}

namespace D24_T2B_D2   // S -> R -> Q -> P
{
public class P { }
public class Q : P { }
public class R : Q { }
public class S : R { }

    public static class Check
    {
        public static void Run()
        {
            OopCheck.T.Expect("D24 T2B(1) diagram 2 possible: 4 lines run (no output)", () =>
            {
                Q q1 = new R();
                P p1 = new Q();
                P p2 = new S();
                P p3 = new R();
            }, "");
            OopCheck.T.Expect("D24 T2B(2) diagram 2: S s1 = (S)p5 fails", () =>
            {
                P p5 = new R();
                S s1 = (S)p5;
            }, "EXCEPTION InvalidCastException");
        }
    }
}

namespace D24_T2B_D3   // R -> S -> Q -> P
{
public class P { }
public class Q : P { }
public class S : Q { }
public class R : S { }

    public static class Check
    {
        public static void Run()
        {
            OopCheck.T.Expect("D24 T2B(1) diagram 3 possible: 4 lines run (no output)", () =>
            {
                Q q1 = new R();
                P p1 = new Q();
                P p2 = new S();
                P p3 = new R();
            }, "");
            OopCheck.T.Expect("D24 T2B(2) diagram 3: S s1 = (S)p5 works", () =>
            {
                P p5 = new R();
                S s1 = (S)p5;
            }, "");
        }
    }
}

namespace D24_T2B_D5   // R -> Q -> S -> P
{
public class P { }
public class S : P { }
public class Q : S { }
public class R : Q { }

    public static class Check
    {
        public static void Run()
        {
            OopCheck.T.Expect("D24 T2B(1) diagram 5 possible: 4 lines run (no output)", () =>
            {
                Q q1 = new R();
                P p1 = new Q();
                P p2 = new S();
                P p3 = new R();
            }, "");
            OopCheck.T.Expect("D24 T2B(2) diagram 5: S s1 = (S)p5 works", () =>
            {
                P p5 = new R();
                S s1 = (S)p5;
            }, "");
        }
    }
}

// ============================================================================
// T3 (slides 24-28): A / B / C trace
// ============================================================================
namespace D24_T3
{
public class A
{
    public int num;
    public A() { num = 1; }
    public A(int n) { num = n; }
    public virtual int F(A x) { return num + x.num; }
    public int G(int k) { return num * k; }
}
public class B : A
{
    public B(int n) : base(n + 1) { }
    public override int F(A x) { return num * x.num; }
    public int F(B x) { return num - x.num; }
}
public class C : B
{
    public C() : base(4) { num = num * 2; }
    public override int F(A x) { return 100 + num; }
}

    public static class Check
    {
        public static void Run()
        {
            A a  = new A();
            A ab = new B(2);
            B b  = new B(5);
            A ac = new C();
            B bc = new C();
            OopCheck.T.Expect("D24 T3 table a.num", () => Console.WriteLine(a.num), "1");
            OopCheck.T.Expect("D24 T3 table ab.num", () => Console.WriteLine(ab.num), "3");
            OopCheck.T.Expect("D24 T3 table b.num", () => Console.WriteLine(b.num), "6");
            OopCheck.T.Expect("D24 T3 table ac.num", () => Console.WriteLine(ac.num), "10");
            OopCheck.T.Expect("D24 T3 table bc.num", () => Console.WriteLine(bc.num), "10");

            OopCheck.T.Expect("D24 T3 line 1 (inner) a.F(b)", () => Console.WriteLine(a.F(b)), "7");
            OopCheck.T.Expect("D24 T3 line 1 ab.G(a.F(b))", () => Console.WriteLine(ab.G(a.F(b))), "21");
            OopCheck.T.Expect("D24 T3 line 2 ab.F(bc)", () => Console.WriteLine(ab.F(bc)), "30");
            OopCheck.T.Expect("D24 T3 line 3 b.F(ab)", () => Console.WriteLine(b.F(ab)), "18");
            OopCheck.T.Expect("D24 T3 line 4 bc.F(b)", () => Console.WriteLine(bc.F(b)), "4");
            OopCheck.T.Expect("D24 T3 line 5 ac.F(ac)", () => Console.WriteLine(ac.F(ac)), "110");
            OopCheck.T.Expect("D24 T3 line 6 ((C)bc).F((B)ab)", () => Console.WriteLine(((C)bc).F((B)ab)), "7");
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
            T.Section("D24 T2A", D24_T2A.Check.Run);
            T.Section("D24 T2B diagram 1", D24_T2B_D1.Check.Run);
            T.Section("D24 T2B diagram 2", D24_T2B_D2.Check.Run);
            T.Section("D24 T2B diagram 3", D24_T2B_D3.Check.Run);
            T.Section("D24 T2B diagram 5", D24_T2B_D5.Check.Run);
            T.Section("D24 T3", D24_T3.Check.Run);

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("SUMMARY d24.cs: " + T.Passed + " passed, " + T.Failed + " failed (expected 25 checks)");
        }
    }
}

// ============================================================================
// COMPILE-ERROR CLAIMS (check manually):
// COMPILE-ERROR CLAIMS (check manually): D24 T2B diagram 4 (Q -> R -> P, S -> P)   Q q1 = new R();   — R is not a Q (the reverse holds).
// COMPILE-ERROR CLAIMS (check manually): D24 T2B diagram 6 (R -> P -> Q, S -> Q)   P p1 = new Q();   — Q is the base of P, not a P (P p2 = new S(); also fails).
// COMPILE-ERROR CLAIMS (check manually): D24 S08/S16 (T1)  items[i].GetIsMonthly()   — reference type Item does not know GetIsMonthly().
// COMPILE-ERROR CLAIMS (check manually): D24 S11           Derived d = b;            — downcast without explicit cast (generic illustration, no classes given).
//
// SKIPPED D24 T1 (a)(2) headers (slide 15): compile as empty field-only classes but make no runtime claim.
// SKIPPED D24 T1 (b) CountMonthly (slide 16): calls Magazine.GetIsMonthly(), which the slide only assumes ("assume Get/Set exist") — would need invented code.
// SKIPPED D24 T1 (c) Insert + before/after array (slide 17: B,M,D1,D2,- + M2 -> B,M,M2,D2,D1): Insert itself compiles inside Library,
//         but Library has no constructor/accessors on the slide to build the "before" array or read the result — would need invented harness code.
// SKIPPED D24 T2C Pet (slide 23): every member body is elided as {…} (and Cat's base Pet is only headers) — cannot compile as shown.
// SKIPPED D24 T2A question skeleton (slide 18) as-is: bodies elided ("…{…}"); checked instead via the slide-19 solution merged into it (see D24_T2A).
// NOT CHECKED: recap homework (2) b.F(bc) and (3) Thickest() — no claimed answer/code on the slides.
