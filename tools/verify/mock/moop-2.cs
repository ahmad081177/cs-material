// Self-check for mock exam site/mock/moop-2.html (paper 899271, Chapter 2, OOP track).
// Run:  pwsh tools/verify/run.ps1 tools/verify/mock/moop-2.cs
// Every Expect = one output line / object-diagram cell / object-table cell CLAIMED by the solution (not recomputed).
// Class code = the solution code (Q10, Q11) or the question code (Q10c Speaker, Q12), left at column 0 inside each namespace.
// Lines the solution calls compile errors are NOT here: see tools/verify/must-fail/moop2-*.cs (list at the end).
using System;
using System.IO;

// ============================================================================
// Q10 a+b: Coin / RareCoin (solution constructors + solution methods)
// ============================================================================
namespace MOOP2_Q10
{
public class Coin
{
    private static int made = 0;
    protected int id;
    private int year;
    protected int value;

    public Coin(int year) : this(year, 1)                      // c[0]
    {
    }
    public Coin(int year, int value)                           // c[1]
    {
        made++;
        this.id = made;
        this.year = year;
        this.value = value;
    }
    public Coin(Coin other) : this(other.year, other.value)    // c[3]
    {
    }
    public override string ToString()
    {
        return "#" + this.id + " " + this.year + " (" + this.value + ")";
    }
    public virtual int Worth()
    {
        return this.value;
    }
}

public class RareCoin : Coin
{
    private int copies;

    public RareCoin(int year) : base(year, 100)                // c[2]
    {
        this.copies = 500;
    }
    public RareCoin(int year, int value) : base(year, value)   // c[4]
    {
        this.copies = 500;
    }
    public RareCoin(Coin other) : base(other)                  // c[5]
    {
        this.value = this.value * 2;
        this.copies = 1;
    }
    public override string ToString()
    {
        return base.ToString() + " rare x" + this.copies;
    }
    public override int Worth()
    {
        return this.value * 3;
    }
    public void Sell()
    {
        this.copies--;
        Console.WriteLine("left " + this.copies);
    }
}

    public static class Check
    {
        public static void Run()
        {
            Coin[] c = new Coin[6];
            c[0] = new Coin(1990);
            c[1] = new Coin(2005, 10);
            c[2] = new RareCoin(1948);
            c[3] = new Coin(c[1]);
            c[4] = new RareCoin(1967, 50);
            c[5] = new RareCoin(c[2]);

            // Part a: object diagram (fields read through the solution's ToString; type via GetType)
            OopCheck.T.Expect("moop-2 Q10a diagram c[0] type", () => Console.WriteLine(c[0].GetType().Name), "Coin");
            OopCheck.T.Expect("moop-2 Q10a diagram c[0] id=1 year=1990 value=1", () => Console.WriteLine(c[0]), "#1 1990 (1)");
            OopCheck.T.Expect("moop-2 Q10a diagram c[1] type", () => Console.WriteLine(c[1].GetType().Name), "Coin");
            OopCheck.T.Expect("moop-2 Q10a diagram c[1] id=2 year=2005 value=10", () => Console.WriteLine(c[1]), "#2 2005 (10)");
            OopCheck.T.Expect("moop-2 Q10a diagram c[2] type", () => Console.WriteLine(c[2].GetType().Name), "RareCoin");
            OopCheck.T.Expect("moop-2 Q10a diagram c[2] id=3 year=1948 value=100 copies=500", () => Console.WriteLine(c[2]), "#3 1948 (100) rare x500");
            OopCheck.T.Expect("moop-2 Q10a diagram c[3] type", () => Console.WriteLine(c[3].GetType().Name), "Coin");
            OopCheck.T.Expect("moop-2 Q10a diagram c[3] id=4 year=2005 value=10", () => Console.WriteLine(c[3]), "#4 2005 (10)");
            OopCheck.T.Expect("moop-2 Q10a diagram c[4] type", () => Console.WriteLine(c[4].GetType().Name), "RareCoin");
            OopCheck.T.Expect("moop-2 Q10a diagram c[4] id=5 year=1967 value=50 copies=500", () => Console.WriteLine(c[4]), "#5 1967 (50) rare x500");
            OopCheck.T.Expect("moop-2 Q10a diagram c[5] type", () => Console.WriteLine(c[5].GetType().Name), "RareCoin");
            OopCheck.T.Expect("moop-2 Q10a diagram c[5] id=6 year=1948 value=200 copies=1", () => Console.WriteLine(c[5]), "#6 1948 (200) rare x1");

            // Part b: the valid code, line by line (in order, state carries over)
            OopCheck.T.Expect("moop-2 Q10b //1 Console.WriteLine(c[0])", () => Console.WriteLine(c[0]), "#1 1990 (1)");
            OopCheck.T.Expect("moop-2 Q10b //2 Console.WriteLine(c[2])", () => Console.WriteLine(c[2]), "#3 1948 (100) rare x500");
            OopCheck.T.Expect("moop-2 Q10b //3 c[1].Worth()", () => Console.WriteLine(c[1].Worth()), "10");
            OopCheck.T.Expect("moop-2 Q10b //4 c[4].Worth()", () => Console.WriteLine(c[4].Worth()), "150");
            OopCheck.T.Expect("moop-2 Q10b //5 ((RareCoin)c[4]).Sell()", () => ((RareCoin)c[4]).Sell(), "left 499");
            OopCheck.T.Expect("moop-2 Q10b //6 ((RareCoin)c[5]).Sell()", () => ((RareCoin)c[5]).Sell(), "left 0");
            OopCheck.T.Expect("moop-2 Q10b //7 Console.WriteLine(c[5])", () => Console.WriteLine(c[5]), "#6 1948 (200) rare x0");
        }
    }
}

// ============================================================================
// Q10 c: Device (solution) + Speaker (question code, unchanged)
// ============================================================================
namespace MOOP2_Q10C
{
public class Device
{
    private string name;
    protected int battery;
    protected static int made = 0;

    public Device(string name)
    {
        this.name = name;
        this.battery = 0;
    }
    public virtual string Info()
    {
        return this.name + " [" + this.battery + "%]";
    }
    protected int Usage(int minutes)
    {
        return minutes * 2;
    }
    public static int GetMade()
    {
        return made;
    }
}

public class Speaker : Device
{
    private int volume;
    public Speaker(string name, int volume) : base(name)
    {
        this.volume = volume;
        this.battery = 100;
        made++;
    }
    public override string Info()
    {
        return base.Info() + ", volume " + this.volume;
    }
    public int Play(int minutes)
    {
        this.battery = this.battery - Usage(minutes);
        return this.battery;
    }
}

    public static class Check
    {
        public static void Run()
        {
            Speaker sp = new Speaker("Mini", 7);
            OopCheck.T.Expect("moop-2 Q10c sp.Info()", () => Console.WriteLine(sp.Info()), "Mini [100%], volume 7");
            OopCheck.T.Expect("moop-2 Q10c sp.Play(10)", () => Console.WriteLine(sp.Play(10)), "80");
            Device d = sp;
            OopCheck.T.Expect("moop-2 Q10c d.Info() (virtual -> Speaker)", () => Console.WriteLine(d.Info()), "Mini [80%], volume 7");
            OopCheck.T.Expect("moop-2 Q10c Device.GetMade()", () => Console.WriteLine(Device.GetMade()), "1");
        }
    }
}

// ============================================================================
// Q11: bakery (solution code). Order gets Add (given in the question) and TEST HELPERS GetAt/GetCount (not part of the answer).
// ============================================================================
namespace MOOP2_Q11
{
public class Product
{
    protected int code;
    protected int price;
    public Product(int code, int price)
    {
        this.code = code;
        this.price = price;
    }
    public int GetCode() { return this.code; }
    public int GetPrice() { return this.price; }
}
public class Bread : Product
{
    private double weight;
    public Bread(int code, int price, double weight) : base(code, price)
    {
        this.weight = weight;
    }
    public double GetWeight() { return this.weight; }
}
public class Cake : Product
{
    protected int layers;
    protected bool hasCream;
    public Cake(int code, int price, int layers, bool hasCream) : base(code, price)
    {
        this.layers = layers;
        this.hasCream = hasCream;
    }
    public int GetLayers() { return this.layers; }
    public bool GetHasCream() { return this.hasCream; }
}
public class BirthdayCake : Cake
{
    private string name;
    private int candles;
    public BirthdayCake(int code, int price, int layers, string name)
        : base(code, price, layers, true)
    {
        this.name = name;
        this.candles = 0;
    }
    public string GetName() { return this.name; }
    public int GetCandles() { return this.candles; }
    public void SetCandles(int candles) { this.candles = candles; }
}
public class CookieBox : Product
{
    private int pieces;
    public CookieBox(int code, int price, int pieces) : base(code, price)
    {
        this.pieces = pieces;
    }
    public int GetPieces() { return this.pieces; }
}
public class Order
{
    private Product[] products;
    private int count;
    public Order()
    {
        this.products = new Product[50];
        this.count = 0;
    }
    public void Add(Product p)      // given in the question
    {
        this.products[this.count] = p;
        this.count++;
    }

    public BirthdayCake MostCandles()
    {
        BirthdayCake best = null;
        for (int i = 0; i < this.count; i++)
        {
            if (this.products[i] is BirthdayCake)
            {
                BirthdayCake b = (BirthdayCake)this.products[i];
                if (best == null || b.GetCandles() > best.GetCandles())
                    best = b;
            }
        }
        return best;
    }

    public int RemoveLightBreads(double minWeight)
    {
        int j = 0;
        int removed = 0;
        for (int i = 0; i < this.count; i++)
        {
            if (this.products[i] is Bread && ((Bread)this.products[i]).GetWeight() < minWeight)
            {
                removed++;
            }
            else
            {
                this.products[j] = this.products[i];
                j++;
            }
        }
        for (int i = j; i < this.count; i++)
            this.products[i] = null;
        this.count = j;
        return removed;
    }

    // TEST HELPERS (not part of the answer)
    public Product GetAt(int i) { return this.products[i]; }
    public int GetCount() { return this.count; }
}

    public static class Check
    {
        private static string Codes(Order o)
        {
            string s = "";
            for (int i = 0; i < o.GetCount(); i++)
                s = s + (i > 0 ? "," : "") + o.GetAt(i).GetCode();
            return s;
        }

        public static void Run()
        {
            BirthdayCake lina = new BirthdayCake(2, 150, 3, "Lina");
            OopCheck.T.Expect("moop-2 Q11a(3) BirthdayCake hasCream = true", () => Console.WriteLine(lina.GetHasCream()), "True");
            OopCheck.T.Expect("moop-2 Q11a(3) BirthdayCake candles = 0", () => Console.WriteLine(lina.GetCandles()), "0");
            OopCheck.T.Expect("moop-2 Q11a(3) BirthdayCake layers passed to base", () => Console.WriteLine(lina.GetLayers()), "3");
            lina.SetCandles(7);
            BirthdayCake omar = new BirthdayCake(5, 200, 4, "Omar");
            omar.SetCandles(9);

            Order o = new Order();
            OopCheck.T.Expect("moop-2 Q11b MostCandles() on an order without birthday cakes = null", () => Console.WriteLine(o.MostCandles() == null), "True");
            o.Add(new Bread(1, 12, 0.5));
            o.Add(lina);
            o.Add(new Cake(3, 90, 2, false));
            o.Add(new Bread(4, 20, 1.0));
            o.Add(omar);
            o.Add(new CookieBox(6, 35, 24));
            o.Add(new Bread(7, 10, 0.4));
            OopCheck.T.Expect("moop-2 Q11b example MostCandles() -> code 5", () => Console.WriteLine(o.MostCandles().GetCode()), "5");

            Order tie = new Order();
            BirthdayCake t1 = new BirthdayCake(11, 1, 1, "A");
            t1.SetCandles(4);
            BirthdayCake t2 = new BirthdayCake(12, 1, 1, "B");
            t2.SetCandles(4);
            tie.Add(new Cake(10, 1, 1, true));
            tie.Add(t1);
            tie.Add(t2);
            OopCheck.T.Expect("moop-2 Q11b tie -> the first one", () => Console.WriteLine(tie.MostCandles().GetCode()), "11");

            OopCheck.T.Expect("moop-2 Q11c example RemoveLightBreads(0.75) returns 2", () => Console.WriteLine(o.RemoveLightBreads(0.75)), "2");
            OopCheck.T.Expect("moop-2 Q11c example remaining codes 2,3,4,5,6", () => Console.WriteLine(Codes(o)), "2,3,4,5,6");
            OopCheck.T.Expect("moop-2 Q11c example count = 5", () => Console.WriteLine(o.GetCount()), "5");
        }
    }
}

// ============================================================================
// Q12: R / S / T / U (question code)
// ============================================================================
namespace MOOP2_Q12
{
public class R
{
    protected int val;
    private static int total = 0;
    public R(int v)
    {
        this.val = v;
        total = total + v;
        Console.WriteLine("R " + total);
    }
    public int GetVal()
    {
        return this.val;
    }
    public virtual int Calc(int k)
    {
        return this.val + k;
    }
    public virtual string Who(S s)
    {
        return "R-S";
    }
    public override string ToString()
    {
        return "R" + this.val;
    }
}
public class U : R
{
    public U() : base(10)
    {
        Console.WriteLine("U " + this.Calc(1));
    }
    public override int Calc(int k)
    {
        return this.val - k;
    }
}
public class S : R
{
    public S(int v) : base(v * 2)
    {
    }
    public string Who(R r)
    {
        return "S-R";
    }
    public override string Who(S s)
    {
        return "S-S";
    }
    public override int Calc(int k)
    {
        return base.Calc(k) * 2;
    }
}
public class T : S
{
    public T() : base(3)
    {
        this.val = this.val + 1;
    }
    public override string ToString()
    {
        return "T" + base.ToString();
    }
    public override string Who(S s)
    {
        return "T-S";
    }
}

    public static class Check
    {
        public static void Run()
        {
            R r1 = null, r2 = null, r3 = null, r4 = null;
            S s1 = null, s2 = null;
            OopCheck.T.Expect("moop-2 Q12a output of Main", () =>
            {
                r1 = new R(4);
                r2 = new S(1);
                s1 = new T();
                r3 = new T();
                r4 = new U();
                s2 = new S(5);
            }, "R 4\nR 6\nR 12\nR 18\nR 28\nU 9\nR 38");

            OopCheck.T.Expect("moop-2 Q12a table r1 object type", () => Console.WriteLine(r1.GetType().Name), "R");
            OopCheck.T.Expect("moop-2 Q12a table r1 val", () => Console.WriteLine(r1.GetVal()), "4");
            OopCheck.T.Expect("moop-2 Q12a table r2 object type", () => Console.WriteLine(r2.GetType().Name), "S");
            OopCheck.T.Expect("moop-2 Q12a table r2 val", () => Console.WriteLine(r2.GetVal()), "2");
            OopCheck.T.Expect("moop-2 Q12a table s1 object type", () => Console.WriteLine(s1.GetType().Name), "T");
            OopCheck.T.Expect("moop-2 Q12a table s1 val", () => Console.WriteLine(s1.GetVal()), "7");
            OopCheck.T.Expect("moop-2 Q12a table r3 object type", () => Console.WriteLine(r3.GetType().Name), "T");
            OopCheck.T.Expect("moop-2 Q12a table r3 val", () => Console.WriteLine(r3.GetVal()), "7");
            OopCheck.T.Expect("moop-2 Q12a table r4 object type", () => Console.WriteLine(r4.GetType().Name), "U");
            OopCheck.T.Expect("moop-2 Q12a table r4 val", () => Console.WriteLine(r4.GetVal()), "10");
            OopCheck.T.Expect("moop-2 Q12a table s2 object type", () => Console.WriteLine(s2.GetType().Name), "S");
            OopCheck.T.Expect("moop-2 Q12a table s2 val", () => Console.WriteLine(s2.GetVal()), "10");

            // Part b (lines 7 and 10 are compile errors -> must-fail/moop2-3.cs, moop2-4.cs)
            OopCheck.T.Expect("moop-2 Q12b line 1 Console.WriteLine(r1)", () => Console.WriteLine(r1), "R4");
            OopCheck.T.Expect("moop-2 Q12b line 2 Console.WriteLine(s1)", () => Console.WriteLine(s1), "TR7");
            OopCheck.T.Expect("moop-2 Q12b line 3 r2.Calc(3)", () => Console.WriteLine(r2.Calc(3)), "10");
            OopCheck.T.Expect("moop-2 Q12b line 4 r3.Calc(1)", () => Console.WriteLine(r3.Calc(1)), "16");
            OopCheck.T.Expect("moop-2 Q12b line 5 s2.Who(s1)", () => Console.WriteLine(s2.Who(s1)), "S-R");
            OopCheck.T.Expect("moop-2 Q12b line 6 r3.Who(s2)", () => Console.WriteLine(r3.Who(s2)), "T-S");
            OopCheck.T.Expect("moop-2 Q12b line 8 ((S)r3).Who((S)r2)", () => Console.WriteLine(((S)r3).Who((S)r2)), "S-R");
            OopCheck.T.Expect("moop-2 Q12b line 9 ((S)r4).Calc(2)", () => Console.WriteLine(((S)r4).Calc(2)), "EXCEPTION InvalidCastException");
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
            T.Section("moop-2 Q10 a+b", MOOP2_Q10.Check.Run);
            T.Section("moop-2 Q10 c", MOOP2_Q10C.Check.Run);
            T.Section("moop-2 Q11", MOOP2_Q11.Check.Run);
            T.Section("moop-2 Q12", MOOP2_Q12.Check.Run);

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("SUMMARY moop-2.cs: " + T.Passed + " passed, " + T.Failed + " failed (expected 53 checks)");
        }
    }
}

// ============================================================================
// COMPILE-ERROR CLAIMS (each one is a separate snippet in tools/verify/must-fail/, run with run-must-fail.ps1):
//   moop2-1.cs  Q10b invalid line 1   c[4].Sell();                  — reference type Coin has no Sell.
//   moop2-2.cs  Q10b invalid line 2   Coin x = new Coin();          — Coin has no parameterless constructor.
//   moop2-3.cs  Q12 line 7            r2.Who(r1)                    — R knows only Who(S); an R does not convert to S.
//   moop2-4.cs  Q12 line 10           U u1 = (U)s1;                 — S and U are unrelated (sibling) classes.
//   moop2-5.cs  Q10c solution note    Device.Info without virtual   — Speaker's "override" would not compile.
// ============================================================================
