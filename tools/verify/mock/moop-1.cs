// Self-check for mock exam site/mock/moop-1.html (paper 899271, Chapter 2, OOP track).
// Run:  pwsh tools/verify/run.ps1 tools/verify/mock/moop-1.cs
// Every Expect = one output line / object-diagram cell / object-table cell CLAIMED by the solution (not recomputed).
// Class code = the solution code (Q10, Q11) or the question code (Q12), left at column 0 inside each namespace.
// Lines the solution calls compile errors are NOT here: see tools/verify/must-fail/moop1-*.cs (list at the end).
using System;
using System.IO;

// ============================================================================
// Q10 a+b: Lamp / SmartLamp (solution constructors + solution methods)
// ============================================================================
namespace MOOP1_Q10
{
public class Lamp
{
    private int watt;
    protected int hours;

    public Lamp()                    // arr[0]
    {
        this.watt = 40;
        this.hours = 0;
    }
    public Lamp(int watt)            // arr[1]
    {
        this.watt = watt;
        this.hours = 0;
    }
    public Lamp(Lamp other)          // arr[2]
    {
        this.watt = other.watt;
        this.hours = other.hours;
    }
    public override string ToString()
    {
        return "Lamp " + this.watt + "W " + this.hours + "h";
    }
    public void Use(int h)
    {
        this.hours = this.hours + h;
    }
}

public class SmartLamp : Lamp
{
    private int level;

    public SmartLamp(int level) : base(10)        // arr[3]
    {
        this.level = level;
    }
    public SmartLamp(Lamp other) : base(other)    // arr[4], arr[5]
    {
        this.level = 1;
    }
    public override string ToString()
    {
        return base.ToString() + " level " + this.level;
    }
    public void Dim()
    {
        if (this.level > 1)
            this.level--;
        Console.WriteLine("level " + this.level);
    }
}

    public static class Check
    {
        public static void Run()
        {
            Lamp[] arr = new Lamp[6];
            arr[0] = new Lamp();
            arr[1] = new Lamp(60);
            arr[2] = new Lamp(arr[1]);
            arr[3] = new SmartLamp(4);
            arr[4] = new SmartLamp(arr[0]);
            arr[5] = new SmartLamp(arr[2]);

            // Part a: object diagram (fields read through the solution's ToString; type via GetType)
            OopCheck.T.Expect("moop-1 Q10a diagram arr[0] type", () => Console.WriteLine(arr[0].GetType().Name), "Lamp");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[0] watt=40 hours=0", () => Console.WriteLine(arr[0]), "Lamp 40W 0h");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[1] type", () => Console.WriteLine(arr[1].GetType().Name), "Lamp");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[1] watt=60 hours=0", () => Console.WriteLine(arr[1]), "Lamp 60W 0h");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[2] type", () => Console.WriteLine(arr[2].GetType().Name), "Lamp");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[2] watt=60 hours=0", () => Console.WriteLine(arr[2]), "Lamp 60W 0h");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[3] type", () => Console.WriteLine(arr[3].GetType().Name), "SmartLamp");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[3] watt=10 hours=0 level=4", () => Console.WriteLine(arr[3]), "Lamp 10W 0h level 4");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[4] type", () => Console.WriteLine(arr[4].GetType().Name), "SmartLamp");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[4] watt=40 hours=0 level=1", () => Console.WriteLine(arr[4]), "Lamp 40W 0h level 1");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[5] type", () => Console.WriteLine(arr[5].GetType().Name), "SmartLamp");
            OopCheck.T.Expect("moop-1 Q10a diagram arr[5] watt=60 hours=0 level=1", () => Console.WriteLine(arr[5]), "Lamp 60W 0h level 1");

            // Part b: the valid code, line by line (in order, state carries over)
            OopCheck.T.Expect("moop-1 Q10b //1 Console.WriteLine(arr[1])", () => Console.WriteLine(arr[1]), "Lamp 60W 0h");
            OopCheck.T.Expect("moop-1 Q10b //2 arr[1].Use(5) (no output)", () => arr[1].Use(5), "");
            OopCheck.T.Expect("moop-1 Q10b //3 Console.WriteLine(arr[1])", () => Console.WriteLine(arr[1]), "Lamp 60W 5h");
            OopCheck.T.Expect("moop-1 Q10b //4 Console.WriteLine(arr[3])", () => Console.WriteLine(arr[3]), "Lamp 10W 0h level 4");
            OopCheck.T.Expect("moop-1 Q10b //5 ((SmartLamp)arr[3]).Dim()", () => ((SmartLamp)arr[3]).Dim(), "level 3");
            OopCheck.T.Expect("moop-1 Q10b //6 ((SmartLamp)arr[4]).Dim()", () => ((SmartLamp)arr[4]).Dim(), "level 1");
            OopCheck.T.Expect("moop-1 Q10b //7 Console.WriteLine(arr[3])", () => Console.WriteLine(arr[3]), "Lamp 10W 0h level 3");
        }
    }
}

// ============================================================================
// Q10 c: hierarchy deduction. Lines: X x1 = new Z(); W w1 = new X(); Y y1 = new Z();  then  Y y2 = (Y)w1;
// Diagram (3) is impossible (compile error) -> must-fail/moop1-3.cs
// ============================================================================
namespace MOOP1_Q10C_D1   // (1) Z -> Y -> X -> W
{
public class W { }
public class X : W { }
public class Y : X { }
public class Z : Y { }

    public static class Check
    {
        public static void Run()
        {
            W w1 = null;
            OopCheck.T.Expect("moop-1 Q10c(1) diagram 1 possible: the 3 lines run", () => { X x1 = new Z(); w1 = new X(); Y y1 = new Z(); Console.WriteLine("ok"); }, "ok");
            OopCheck.T.Expect("moop-1 Q10c(2) diagram 1 eliminated: Y y2 = (Y)w1 throws", () => { Y y2 = (Y)w1; Console.WriteLine("ok"); }, "EXCEPTION InvalidCastException");
        }
    }
}

namespace MOOP1_Q10C_D2   // (2) Z -> X -> Y -> W
{
public class W { }
public class Y : W { }
public class X : Y { }
public class Z : X { }

    public static class Check
    {
        public static void Run()
        {
            W w1 = null;
            OopCheck.T.Expect("moop-1 Q10c(1) diagram 2 possible: the 3 lines run", () => { X x1 = new Z(); w1 = new X(); Y y1 = new Z(); Console.WriteLine("ok"); }, "ok");
            OopCheck.T.Expect("moop-1 Q10c(2) diagram 2 still possible: Y y2 = (Y)w1 runs", () => { Y y2 = (Y)w1; Console.WriteLine("ok"); }, "ok");
        }
    }
}

namespace MOOP1_Q10C_D4   // (4) Z -> X -> W -> Y
{
public class Y { }
public class W : Y { }
public class X : W { }
public class Z : X { }

    public static class Check
    {
        public static void Run()
        {
            W w1 = null;
            OopCheck.T.Expect("moop-1 Q10c(1) diagram 4 possible: the 3 lines run", () => { X x1 = new Z(); w1 = new X(); Y y1 = new Z(); Console.WriteLine("ok"); }, "ok");
            OopCheck.T.Expect("moop-1 Q10c(2) diagram 4 still possible: Y y2 = (Y)w1 runs", () => { Y y2 = (Y)w1; Console.WriteLine("ok"); }, "ok");
        }
    }
}

// ============================================================================
// Q11: Parcel hierarchy (solution code). Depot gets two TEST HELPERS (GetAt, GetCount) that are not part of the answer.
// ============================================================================
namespace MOOP1_Q11
{
public class Parcel
{
    protected int code;
    protected double weight;
    protected int price;
    public Parcel(int code, double weight, int price)
    {
        this.code = code;
        this.weight = weight;
        this.price = price;
    }
    public int GetCode() { return this.code; }
    public double GetWeight() { return this.weight; }
    public int GetPrice() { return this.price; }
}
public class ExpressParcel : Parcel
{
    protected int hours;
    public ExpressParcel(int code, double weight, int price, int hours) : base(code, weight, price)
    {
        this.hours = hours;
    }
    public int GetHours() { return this.hours; }
}
public class ColdParcel : ExpressParcel
{
    private int maxTemp;
    private bool hasIce;
    public ColdParcel(int code, double weight, int price, int hours, int maxTemp)
        : base(code, weight, price, hours)
    {
        this.maxTemp = maxTemp;
        this.hasIce = maxTemp < 0;
    }
    public int GetMaxTemp() { return this.maxTemp; }
    public bool GetHasIce() { return this.hasIce; }
}
public class BulkyParcel : Parcel
{
    private int volume;
    public BulkyParcel(int code, double weight, int price, int volume) : base(code, weight, price)
    {
        this.volume = volume;
    }
    public int GetVolume() { return this.volume; }
}
public class Depot
{
    private Parcel[] parcels;
    private int count;
    public Depot()
    {
        this.parcels = new Parcel[500];
        this.count = 0;
    }

    public double AvgExpressPrice(int h)
    {
        int sum = 0;
        int n = 0;
        for (int i = 0; i < this.count; i++)
        {
            if (this.parcels[i] is ExpressParcel)
            {
                ExpressParcel e = (ExpressParcel)this.parcels[i];
                if (e.GetHours() <= h)
                {
                    sum = sum + e.GetPrice();
                    n++;
                }
            }
        }
        if (n == 0)
            return 0;
        return (double)sum / n;
    }

    public bool Add(Parcel p)
    {
        if (this.count == this.parcels.Length)
            return false;
        if (p is ColdParcel)
        {
            int pos = 0;
            while (pos < this.count && this.parcels[pos] is ColdParcel)
                pos++;
            for (int i = this.count; i > pos; i--)
                this.parcels[i] = this.parcels[i - 1];
            this.parcels[pos] = p;
        }
        else
        {
            this.parcels[this.count] = p;
        }
        this.count++;
        return true;
    }

    // TEST HELPERS (not part of the answer)
    public Parcel GetAt(int i) { return this.parcels[i]; }
    public int GetCount() { return this.count; }
}

    public static class Check
    {
        private static string Codes(Depot d)
        {
            string s = "";
            for (int i = 0; i < d.GetCount(); i++)
                s = s + (i > 0 ? "," : "") + d.GetAt(i).GetCode();
            return s;
        }

        public static void Run()
        {
            Depot d = new Depot();
            OopCheck.T.Expect("moop-1 Q11c Add Parcel(1) returns true", () => Console.WriteLine(d.Add(new Parcel(1, 2.0, 30))), "True");
            d.Add(new ExpressParcel(2, 1.0, 50, 24));
            d.Add(new ColdParcel(3, 1.5, 80, 12, -5));
            d.Add(new BulkyParcel(4, 10.0, 120, 300));
            d.Add(new ColdParcel(5, 0.5, 40, 48, 4));
            d.Add(new ExpressParcel(6, 2.0, 70, 6));
            OopCheck.T.Expect("moop-1 Q11c example order of codes 3,5,1,2,4,6", () => Console.WriteLine(Codes(d)), "3,5,1,2,4,6");
            OopCheck.T.Expect("moop-1 Q11c count after 6 adds", () => Console.WriteLine(d.GetCount()), "6");

            OopCheck.T.Expect("moop-1 Q11b AvgExpressPrice(12) = 75", () => Console.WriteLine(d.AvgExpressPrice(12)), "75");
            OopCheck.T.Expect("moop-1 Q11b AvgExpressPrice(48) = 60", () => Console.WriteLine(d.AvgExpressPrice(48)), "60");
            OopCheck.T.Expect("moop-1 Q11b AvgExpressPrice(5) = 0", () => Console.WriteLine(d.AvgExpressPrice(5)), "0");

            OopCheck.T.Expect("moop-1 Q11a(3) ColdParcel(maxTemp -5) hasIce", () => Console.WriteLine(new ColdParcel(9, 1, 1, 1, -5).GetHasIce()), "True");
            OopCheck.T.Expect("moop-1 Q11a(3) ColdParcel(maxTemp 4) no ice", () => Console.WriteLine(new ColdParcel(9, 1, 1, 1, 4).GetHasIce()), "False");
            OopCheck.T.Expect("moop-1 Q11a(3) ColdParcel passes hours to base", () => Console.WriteLine(new ColdParcel(9, 1, 1, 7, 4).GetHours()), "7");

            Depot full = new Depot();
            for (int i = 0; i < 500; i++)
                full.Add(new Parcel(i, 1, 1));
            OopCheck.T.Expect("moop-1 Q11c full depot -> false", () => Console.WriteLine(full.Add(new ColdParcel(999, 1, 1, 1, 1))), "False");
            OopCheck.T.Expect("moop-1 Q11c full depot count unchanged", () => Console.WriteLine(full.GetCount()), "500");
        }
    }
}

// ============================================================================
// Q12: K / L / M / N (question code)
// ============================================================================
namespace MOOP1_Q12
{
public class K
{
    public int num;
    protected static int count = 0;
    public K()
    {
        count++;
        this.num = count * 10;
        Console.WriteLine("K() num=" + this.num);
    }
    public K(int n)
    {
        count++;
        this.num = n;
        Console.WriteLine("K(int) num=" + this.num);
    }
    public virtual int Get()
    {
        return this.num;
    }
    public int Act(K other)
    {
        return this.Get() + other.Get();
    }
    public virtual int Act(int k)
    {
        return this.num * k;
    }
}
public class L : K
{
    public L() : base(3)
    {
        this.num = this.num + count;
        Console.WriteLine("L() num=" + this.num);
    }
    public L(int n) : base()
    {
        this.num = this.num + n;
    }
    public override int Get()
    {
        return this.num + 1;
    }
    public int Act(L other)
    {
        return other.num - this.num;
    }
}
public class M : L
{
    public M() : base(5)
    {
        Console.WriteLine("M() num=" + this.num);
    }
    public override int Act(int k)
    {
        return base.Act(k) + 1;
    }
    public int Twice()
    {
        return this.Get() * 2;
    }
}
public class N : K
{
    public N() : base(7)
    {
    }
    public override int Get()
    {
        return -this.num;
    }
}

// TEST HELPER (not part of the question): reads the protected static counter.
public class Probe : K
{
    public static int Count() { return count; }
}

    public static class Check
    {
        public static void Run()
        {
            K k1 = null, k2 = null, k3 = null, k4 = null;
            L l1 = null, l2 = null;
            OopCheck.T.Expect("moop-1 Q12a output of Main", () =>
            {
                k1 = new K();
                k2 = new L();
                l1 = new M();
                k3 = new N();
                k4 = new M();
                l2 = new L(4);
            }, "K() num=10\nK(int) num=3\nL() num=5\nK() num=30\nM() num=35\nK(int) num=7\nK() num=50\nM() num=55\nK() num=60");

            OopCheck.T.Expect("moop-1 Q12a table k1 object type", () => Console.WriteLine(k1.GetType().Name), "K");
            OopCheck.T.Expect("moop-1 Q12a table k1.num", () => Console.WriteLine(k1.num), "10");
            OopCheck.T.Expect("moop-1 Q12a table k2 object type", () => Console.WriteLine(k2.GetType().Name), "L");
            OopCheck.T.Expect("moop-1 Q12a table k2.num", () => Console.WriteLine(k2.num), "5");
            OopCheck.T.Expect("moop-1 Q12a table l1 object type", () => Console.WriteLine(l1.GetType().Name), "M");
            OopCheck.T.Expect("moop-1 Q12a table l1.num", () => Console.WriteLine(l1.num), "35");
            OopCheck.T.Expect("moop-1 Q12a table k3 object type", () => Console.WriteLine(k3.GetType().Name), "N");
            OopCheck.T.Expect("moop-1 Q12a table k3.num", () => Console.WriteLine(k3.num), "7");
            OopCheck.T.Expect("moop-1 Q12a table k4 object type", () => Console.WriteLine(k4.GetType().Name), "M");
            OopCheck.T.Expect("moop-1 Q12a table k4.num", () => Console.WriteLine(k4.num), "55");
            OopCheck.T.Expect("moop-1 Q12a table l2 object type", () => Console.WriteLine(l2.GetType().Name), "L");
            OopCheck.T.Expect("moop-1 Q12a table l2.num", () => Console.WriteLine(l2.num), "64");
            OopCheck.T.Expect("moop-1 Q12a count at the end", () => Console.WriteLine(Probe.Count()), "6");

            // Part b (lines 7 and 10 are compile errors -> must-fail/moop1-4.cs, moop1-5.cs)
            OopCheck.T.Expect("moop-1 Q12b line 1 k2.Get()", () => Console.WriteLine(k2.Get()), "6");
            OopCheck.T.Expect("moop-1 Q12b line 2 k3.Act(k2)", () => Console.WriteLine(k3.Act(k2)), "-1");
            OopCheck.T.Expect("moop-1 Q12b line 3 l1.Act(l2)", () => Console.WriteLine(l1.Act(l2)), "29");
            OopCheck.T.Expect("moop-1 Q12b line 4 k4.Act(l2)", () => Console.WriteLine(k4.Act(l2)), "121");
            OopCheck.T.Expect("moop-1 Q12b line 5 k4.Act(2)", () => Console.WriteLine(k4.Act(2)), "111");
            OopCheck.T.Expect("moop-1 Q12b line 6 l1.Act(3)", () => Console.WriteLine(l1.Act(3)), "106");
            OopCheck.T.Expect("moop-1 Q12b line 8 ((L)k4).Act((L)k2)", () => Console.WriteLine(((L)k4).Act((L)k2)), "-50");
            OopCheck.T.Expect("moop-1 Q12b line 9 ((M)k2).Twice()", () => Console.WriteLine(((M)k2).Twice()), "EXCEPTION InvalidCastException");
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
            T.Section("moop-1 Q10 a+b", MOOP1_Q10.Check.Run);
            T.Section("moop-1 Q10 c diagram 1", MOOP1_Q10C_D1.Check.Run);
            T.Section("moop-1 Q10 c diagram 2", MOOP1_Q10C_D2.Check.Run);
            T.Section("moop-1 Q10 c diagram 4", MOOP1_Q10C_D4.Check.Run);
            T.Section("moop-1 Q11", MOOP1_Q11.Check.Run);
            T.Section("moop-1 Q12", MOOP1_Q12.Check.Run);

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("SUMMARY moop-1.cs: " + T.Passed + " passed, " + T.Failed + " failed (expected 58 checks)");
        }
    }
}

// ============================================================================
// COMPILE-ERROR CLAIMS (each one is a separate snippet in tools/verify/must-fail/, run with run-must-fail.ps1):
//   moop1-1.cs  Q10b invalid line 1   arr[3].Dim();                 — reference type Lamp has no Dim.
//   moop1-2.cs  Q10b invalid line 2   Lamp x = new SmartLamp();     — SmartLamp has no parameterless constructor.
//   moop1-3.cs  Q10c diagram (3)      Y y1 = new Z();               — in diagram 3 Z is not a Y.
//   moop1-4.cs  Q12 line 7            k2.Twice()                    — reference type K has no Twice.
//   moop1-5.cs  Q12 line 10           N n1 = k3;                    — no implicit conversion from K to N.
// ============================================================================
