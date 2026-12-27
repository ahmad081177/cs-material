// Self-check for mock exam site/mock/m371-1.html (paper 899371, mock 1).
// Run:  pwsh tools/verify/run.ps1 tools/verify/mock/m371-1.cs
// Every Expect = one output line / return value / trace row CLAIMED by the question text or the solution.
// Solution code is copied as in the solution boxes (static methods wrapped in a class "Sol").
// Labels: "Q<n>" = question n, "(a)/(b)/(c)/(d)" = part.
using System;
using System.IO;

// ============================================================================
// Q1: digits trace
// ============================================================================
namespace M1_Q1
{
    public static class Sol
    {
        // the snippet from the question, with the first line replaced by a parameter
        public static void Snippet(int n)
        {
            int a = 0, b = 0;
            while (n > 0)
            {
                int d = n % 10;
                if (d % 2 == 0)
                    a = a * 10 + d;
                else
                    b = b + d;
                n = n / 10;
            }
            Console.WriteLine(a + " " + b);
        }

        // same snippet, printing one trace-table row (n d a b) after every iteration
        public static void Traced(int n)
        {
            int a = 0, b = 0;
            while (n > 0)
            {
                int d = n % 10;
                if (d % 2 == 0)
                    a = a * 10 + d;
                else
                    b = b + d;
                n = n / 10;
                Console.WriteLine(n + " " + d + " " + a + " " + b);
            }
        }
    }

    public static class Check
    {
        public static void Run()
        {
            OopCheck.T.Expect("M1 Q1 (a) trace rows n d a b", () => Sol.Traced(52814),
                "5281 4 4 0\n528 1 4 1\n52 8 48 1\n5 2 482 1\n0 5 482 6");
            OopCheck.T.Expect("M1 Q1 (a) output n=52814", () => Sol.Snippet(52814), "482 6");
            OopCheck.T.Expect("M1 Q1 (b) 7460", () => Sol.Snippet(7460), "64 7");
            OopCheck.T.Expect("M1 Q1 (b) 4760", () => Sol.Snippet(4760), "64 7");
            OopCheck.T.Expect("M1 Q1 (b) 4670", () => Sol.Snippet(4670), "64 7");
            OopCheck.T.Expect("M1 Q1 (b) 4607", () => Sol.Snippet(4607), "64 7");
            OopCheck.T.Expect("M1 Q1 (b) key note: 467 (3 digits) also prints 64 7", () => Sol.Snippet(467), "64 7");
            // claim: these four are the ONLY 4-digit inputs that print "64 7"
            OopCheck.T.Expect("M1 Q1 (b) the only 4-digit answers", () =>
            {
                string found = "";
                for (int n = 1000; n <= 9999; n++)
                {
                    StringWriter sw = new StringWriter();
                    TextWriter old = Console.Out;
                    Console.SetOut(sw);
                    Sol.Snippet(n);
                    Console.SetOut(old);
                    if (sw.ToString().Trim() == "64 7")
                        found = found + n + " ";
                }
                Console.WriteLine(found.Trim());
            }, "4607 4670 4760 7460");
            OopCheck.T.Expect("M1 Q1 (c) n=3000", () => Sol.Snippet(3000), "0 3");
        }
    }
}

// ============================================================================
// Q2: hiking trail heights
// ============================================================================
namespace M1_Q2
{
    public static class Sol
    {
        public static int[] Diffs(int[] h)
        {
            int[] d = new int[h.Length - 1];
            for (int i = 0; i < d.Length; i++)
                d[i] = h[i + 1] - h[i];
            return d;
        }

        public static int TotalUp(int[] h)
        {
            int[] d = Diffs(h);
            int sum = 0;
            for (int i = 0; i < d.Length; i++)
            {
                if (d[i] > 0)
                    sum += d[i];
            }
            return sum;
        }

        public static int LongestClimbStart(int[] h)
        {
            int[] d = Diffs(h);
            int bestStart = -1, bestLen = 0;
            int start = 0, len = 0;
            for (int i = 0; i < d.Length; i++)
            {
                if (d[i] > 0)
                {
                    if (len == 0)
                        start = i;
                    len++;
                    if (len > bestLen)
                    {
                        bestLen = len;
                        bestStart = start;
                    }
                }
                else
                    len = 0;
            }
            return bestStart;
        }
    }

    public static class Check
    {
        static void Print(int[] a)
        {
            string s = "";
            for (int i = 0; i < a.Length; i++)
                s = s + (i > 0 ? " " : "") + a[i];
            Console.WriteLine(s);
        }

        public static void Run()
        {
            int[] h = { 120, 135, 150, 140, 160, 175, 190, 185 };
            OopCheck.T.Expect("M1 Q2 (a) Diffs(example)", () => Print(Sol.Diffs(h)), "15 15 -10 20 15 15 -5");
            OopCheck.T.Expect("M1 Q2 (b) TotalUp(example)", () => Console.WriteLine(Sol.TotalUp(h)), "80");
            OopCheck.T.Expect("M1 Q2 (c) LongestClimbStart(example)", () => Console.WriteLine(Sol.LongestClimbStart(h)), "3");
            OopCheck.T.Expect("M1 Q2 (c) h[3] is 140", () => Console.WriteLine(h[3]), "140");
            int[] down = { 50, 40, 30 };
            OopCheck.T.Expect("M1 Q2 sol TotalUp({50,40,30})", () => Console.WriteLine(Sol.TotalUp(down)), "0");
            OopCheck.T.Expect("M1 Q2 sol LongestClimbStart({50,40,30})", () => Console.WriteLine(Sol.LongestClimbStart(down)), "-1");
            int[] tie = { 1, 2, 3, 2, 3, 4 };
            OopCheck.T.Expect("M1 Q2 sol LongestClimbStart(tie) = first", () => Console.WriteLine(Sol.LongestClimbStart(tie)), "0");
            OopCheck.T.Expect("M1 Q2 (a) does not change h", () => { Sol.Diffs(h); Print(h); }, "120 135 150 140 160 175 190 185");
        }
    }
}

// ============================================================================
// Q3: passwords and compression (string)
// ============================================================================
namespace M1_Q3
{
    public static class Sol
    {
        public static bool IsStrong(string p)
        {
            if (p.Length < 8)
                return false;
            bool digit = false, upper = false;
            for (int i = 0; i < p.Length; i++)
            {
                char c = p[i];
                if (c >= '0' && c <= '9')
                    digit = true;
                if (c >= 'A' && c <= 'Z')
                    upper = true;
                if (i > 0 && p[i] == p[i - 1])
                    return false;
            }
            return digit && upper;
        }

        public static string Compress(string s)
        {
            string r = "";
            int i = 0;
            while (i < s.Length)
            {
                int j = i;
                while (j < s.Length && s[j] == s[i])
                    j++;
                int k = j - i;          // length of the group that starts at i
                r = r + s[i];
                if (k > 1)
                    r = r + k;
                i = j;                  // jump to the next group
            }
            return r;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            OopCheck.T.Expect("M1 Q3 (a) Kite7Bird", () => Console.WriteLine(Sol.IsStrong("Kite7Bird")), "True");
            OopCheck.T.Expect("M1 Q3 (a) Sun2Moon8 (oo)", () => Console.WriteLine(Sol.IsStrong("Sun2Moon8")), "False");
            OopCheck.T.Expect("M1 Q3 (a) abc12345 (no upper)", () => Console.WriteLine(Sol.IsStrong("abc12345")), "False");
            OopCheck.T.Expect("M1 Q3 (a) Ab1 (short)", () => Console.WriteLine(Sol.IsStrong("Ab1")), "False");
            // the solution says Sun2Moon8 fails ONLY because of "oo": the same text with the second o upper-case passes
            OopCheck.T.Expect("M1 Q3 sol Sun2Moon8 fails only because of oo (Sun2MoOn8 passes)", () => Console.WriteLine(Sol.IsStrong("Sun2MoOn8")), "True");
            OopCheck.T.Expect("M1 Q3 (b) AAABCC", () => Console.WriteLine(Sol.Compress("AAABCC")), "A3BC2");
            OopCheck.T.Expect("M1 Q3 (b) xyz", () => Console.WriteLine(Sol.Compress("xyz")), "xyz");
            OopCheck.T.Expect("M1 Q3 (b) aabaa", () => Console.WriteLine(Sol.Compress("aabaa")), "a2ba2");
            OopCheck.T.Expect("M1 Q3 (b) 11 x p", () => Console.WriteLine(Sol.Compress("ppppppppppp")), "p11");
        }
    }
}

// ============================================================================
// Q4: TravelCard
// ============================================================================
namespace M1_Q4
{
public class TravelCard
{
    private string owner;
    private bool isStudent;
    private double balance;
    private int ridesToday;

    // (a)
    public TravelCard(string owner, bool isStudent)
    {
        this.owner = owner;
        this.isStudent = isStudent;
        this.balance = 0;
        this.ridesToday = 0;
    }

    public string GetOwner() { return this.owner; }
    public bool GetIsStudent() { return this.isStudent; }
    public double GetBalance() { return this.balance; }
    public int GetRidesToday() { return this.ridesToday; }

    // (b)
    public bool Load(double amount)
    {
        if (amount >= 10 && amount <= 500)
        {
            this.balance += amount;
            return true;
        }
        return false;
    }

    // (c)(1)
    public double NextPrice()
    {
        if (this.ridesToday >= 3)
            return 0;
        if (this.isStudent)
            return 3.0;
        return 6.0;
    }

    // (c)(2)
    public bool Ride()
    {
        double price = NextPrice();
        if (this.balance < price)
            return false;
        this.balance -= price;
        this.ridesToday++;
        return true;
    }
}

    public static class Sol
    {
        // (d) external method (in the class of Main)
        public static int CannotRide(TravelCard[] cards)
        {
            int count = 0;
            for (int i = 0; i < cards.Length; i++)
            {
                if (cards[i].GetBalance() < cards[i].NextPrice())
                {
                    Console.WriteLine(cards[i].GetOwner());
                    count++;
                }
            }
            return count;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            TravelCard c = new TravelCard("Rami", true);
            OopCheck.T.Expect("M1 Q4 (a) new card balance 0", () => Console.WriteLine(c.GetBalance()), "0");
            OopCheck.T.Expect("M1 Q4 (a) new card rides 0", () => Console.WriteLine(c.GetRidesToday()), "0");
            OopCheck.T.Expect("M1 Q4 example c.Load(10)", () => Console.WriteLine(c.Load(10)), "True");
            OopCheck.T.Expect("M1 Q4 example ride 1 price 3", () => Console.WriteLine(c.NextPrice()), "3");
            OopCheck.T.Expect("M1 Q4 example ride 1", () => Console.WriteLine(c.Ride()), "True");
            OopCheck.T.Expect("M1 Q4 example ride 2", () => Console.WriteLine(c.Ride()), "True");
            OopCheck.T.Expect("M1 Q4 example ride 3", () => Console.WriteLine(c.Ride()), "True");
            OopCheck.T.Expect("M1 Q4 example balance after 3 rides", () => Console.WriteLine(c.GetBalance()), "1");
            OopCheck.T.Expect("M1 Q4 example 4th ride price 0", () => Console.WriteLine(c.NextPrice()), "0");
            OopCheck.T.Expect("M1 Q4 example 4th ride", () => Console.WriteLine(c.Ride()), "True");
            OopCheck.T.Expect("M1 Q4 example balance stays 1", () => Console.WriteLine(c.GetBalance()), "1");
            OopCheck.T.Expect("M1 Q4 example c.Load(5)", () => Console.WriteLine(c.Load(5)), "False");
            OopCheck.T.Expect("M1 Q4 (b) Load(500) inclusive", () => Console.WriteLine(new TravelCard("X", false).Load(500)), "True");

            TravelCard nour = new TravelCard("Nour", false);
            TravelCard salim = new TravelCard("Salim", false);
            salim.Load(10);
            salim.Ride();
            OopCheck.T.Expect("M1 Q4 (d) Salim balance 4", () => Console.WriteLine(salim.GetBalance()), "4");
            OopCheck.T.Expect("M1 Q4 (d) Salim next price 6", () => Console.WriteLine(salim.NextPrice()), "6");
            TravelCard lana = new TravelCard("Lana", true);
            lana.Load(10);
            TravelCard nourFail = new TravelCard("N2", false);
            OopCheck.T.Expect("M1 Q4 (c)(2) Ride with 0 balance", () => Console.WriteLine(nourFail.Ride() + " " + nourFail.GetRidesToday()), "False 0");
            TravelCard[] cards = { c, nour, salim, lana };
            OopCheck.T.Expect("M1 Q4 (d) CannotRide prints + returns", () => Console.WriteLine(Sol.CannotRide(cards)), "Nour\nSalim\n2");
            // balance exactly equal to the price is enough
            TravelCard eq = new TravelCard("Eq", false);
            eq.Load(12);
            eq.Ride();
            OopCheck.T.Expect("M1 Q4 sol balance == price is enough", () => Console.WriteLine(eq.Ride() + " " + eq.GetBalance()), "True 0");
        }
    }
}

// ============================================================================
// Q5: Greenhouse
// ============================================================================
namespace M1_Q5
{
public class Plant
{
    private string kind;     // kind of plant, e.g. "Mint"
    private double height;   // height in cm
    private int days;        // days since the last watering

    public Plant(string kind, double height)
    {
        this.kind = kind;
        this.height = height;
        this.days = 0;
    }
    public string GetKind() { return this.kind; }
    public double GetHeight() { return this.height; }
    public int GetDays() { return this.days; }
    public void SetDays(int days) { this.days = days; }
}

public class Greenhouse
{
    private Plant[] plants;
    private int count;

    // (a)(1)
    public Greenhouse(int capacity)
    {
        this.plants = new Plant[capacity];
        this.count = 0;
    }

    // (a)(2)
    public bool Add(Plant p)
    {
        if (this.count == this.plants.Length)
            return false;
        this.plants[this.count] = p;
        this.count++;
        return true;
    }

    // (b)
    public int Water(string kind)
    {
        int watered = 0;
        for (int i = 0; i < this.count; i++)
        {
            if (this.plants[i].GetKind() == kind && this.plants[i].GetDays() >= 1)
            {
                this.plants[i].SetDays(0);
                watered++;
            }
        }
        return watered;
    }

    // (c)
    public string MostCommonKind()
    {
        string best = "";
        int bestCount = 0;
        for (int i = 0; i < this.count; i++)
        {
            int c = 0;
            for (int j = 0; j < this.count; j++)
            {
                if (this.plants[j].GetKind() == this.plants[i].GetKind())
                    c++;
            }
            if (c > bestCount)
            {
                bestCount = c;
                best = this.plants[i].GetKind();
            }
        }
        return best;
    }
}

    public static class Check
    {
        public static void Run()
        {
            Greenhouse g = new Greenhouse(6);
            string[] kinds = { "Tomato", "Mint", "Tomato", "Basil", "Mint", "Mint" };
            double[] hs = { 40, 12, 55, 20, 15, 9 };
            int[] days = { 3, 1, 0, 2, 0, 4 };
            Plant[] ps = new Plant[6];
            string adds = "";
            for (int i = 0; i < 6; i++)
            {
                ps[i] = new Plant(kinds[i], hs[i]);
                adds = adds + g.Add(ps[i]) + " ";
            }
            OopCheck.T.Expect("M1 Q5 example 6 x Add", () => Console.WriteLine(adds.Trim()), "True True True True True True");
            OopCheck.T.Expect("M1 Q5 example Add(Sage) full", () => Console.WriteLine(g.Add(new Plant("Sage", 30))), "False");
            for (int i = 0; i < 6; i++)
                ps[i].SetDays(days[i]);
            OopCheck.T.Expect("M1 Q5 example Water(\"Mint\")", () => Console.WriteLine(g.Water("Mint")), "2");
            OopCheck.T.Expect("M1 Q5 sol Mint days after watering", () => Console.WriteLine(ps[1].GetDays() + " " + ps[4].GetDays() + " " + ps[5].GetDays()), "0 0 0");
            OopCheck.T.Expect("M1 Q5 example MostCommonKind", () => Console.WriteLine(g.MostCommonKind()), "Mint");

            Greenhouse t = new Greenhouse(4);
            t.Add(new Plant("Tomato", 1)); t.Add(new Plant("Mint", 1)); t.Add(new Plant("Tomato", 1)); t.Add(new Plant("Mint", 1));
            OopCheck.T.Expect("M1 Q5 sol tie -> Tomato", () => Console.WriteLine(t.MostCommonKind()), "Tomato");
            OopCheck.T.Expect("M1 Q5 (c) empty -> \"\"", () => Console.WriteLine("[" + new Greenhouse(3).MostCommonKind() + "]"), "[]");
            Greenhouse half = new Greenhouse(5);
            half.Add(new Plant("Mint", 1));
            OopCheck.T.Expect("M1 Q5 sol MostCommonKind with null cells after count", () => Console.WriteLine(half.MostCommonKind()), "Mint");
        }
    }
}

// ============================================================================
// Q6: rotating numbers
// ============================================================================
namespace M1_Q6
{
    public static class Sol
    {
        public static int Rotate(int n)
        {
            int p = 1;
            while (p * 10 <= n)       // p = 10 to the power (number of digits - 1)
                p *= 10;
            return (n % p) * 10 + n / p;
        }

        public static int CountDigits(int n)
        {
            int c = 0;
            while (n > 0)
            {
                c++;
                n /= 10;
            }
            return c;
        }

        public static bool IsRotationOf(int a, int b)
        {
            int x = a;
            int len = CountDigits(a);
            for (int i = 0; i < len; i++)   // a has exactly len different rotations (including a)
            {
                if (x == b)
                    return true;
                x = Rotate(x);
            }
            return false;
        }

        public static bool IsPrime(int n)
        {
            if (n < 2)
                return false;
            for (int d = 2; d * d <= n; d++)
            {
                if (n % d == 0)
                    return false;
            }
            return true;
        }

        public static bool IsCircularPrime(int n)
        {
            int x = n;
            int len = CountDigits(n);
            for (int i = 0; i < len; i++)
            {
                if (!IsPrime(x))
                    return false;
                x = Rotate(x);
            }
            return true;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            OopCheck.T.Expect("M1 Q6 (a) Rotate(5283)", () => Console.WriteLine(Sol.Rotate(5283)), "2835");
            OopCheck.T.Expect("M1 Q6 (a) Rotate(7)", () => Console.WriteLine(Sol.Rotate(7)), "7");
            OopCheck.T.Expect("M1 Q6 sol rotations of 5283", () => Console.WriteLine(Sol.Rotate(5283) + " " + Sol.Rotate(2835) + " " + Sol.Rotate(8352) + " " + Sol.Rotate(3528)), "2835 8352 3528 5283");
            OopCheck.T.Expect("M1 Q6 sol Rotate(105) loses the zero", () => Console.WriteLine(Sol.Rotate(105)), "51");
            OopCheck.T.Expect("M1 Q6 (b) IsRotationOf(5283, 8352)", () => Console.WriteLine(Sol.IsRotationOf(5283, 8352)), "True");
            OopCheck.T.Expect("M1 Q6 (b) IsRotationOf(5283, 3528)", () => Console.WriteLine(Sol.IsRotationOf(5283, 3528)), "True");
            OopCheck.T.Expect("M1 Q6 (b) IsRotationOf(5283, 5238)", () => Console.WriteLine(Sol.IsRotationOf(5283, 5238)), "False");
            OopCheck.T.Expect("M1 Q6 (b) b equal to a", () => Console.WriteLine(Sol.IsRotationOf(5283, 5283)), "True");
            OopCheck.T.Expect("M1 Q6 (c) 197", () => Console.WriteLine(Sol.IsCircularPrime(197)), "True");
            OopCheck.T.Expect("M1 Q6 (c) 197 rotations 971 719 prime", () => Console.WriteLine(Sol.Rotate(197) + " " + Sol.Rotate(971) + " " + Sol.IsPrime(971) + " " + Sol.IsPrime(719)), "971 719 True True");
            OopCheck.T.Expect("M1 Q6 (c) 113", () => Console.WriteLine(Sol.IsCircularPrime(113)), "True");
            OopCheck.T.Expect("M1 Q6 (c) 19", () => Console.WriteLine(Sol.IsCircularPrime(19)), "False");
            OopCheck.T.Expect("M1 Q6 (c) 19 -> 91 = 7*13 not prime", () => Console.WriteLine(Sol.Rotate(19) + " " + Sol.IsPrime(91) + " " + (7 * 13)), "91 False 91");
            OopCheck.T.Expect("M1 Q6 (c) 23", () => Console.WriteLine(Sol.IsCircularPrime(23)), "False");
            OopCheck.T.Expect("M1 Q6 key IsPrime(1) false", () => Console.WriteLine(Sol.IsPrime(1)), "False");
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
            T.Section("M1 Q1", M1_Q1.Check.Run);
            T.Section("M1 Q2", M1_Q2.Check.Run);
            T.Section("M1 Q3", M1_Q3.Check.Run);
            T.Section("M1 Q4", M1_Q4.Check.Run);
            T.Section("M1 Q5", M1_Q5.Check.Run);
            T.Section("M1 Q6", M1_Q6.Check.Run);

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("SUMMARY m371-1.cs: " + T.Passed + " passed, " + T.Failed + " failed (expected 67 checks)");
        }
    }
}

// NOT CHECKED (no concrete runnable claim): grading keys / deductions; Q1 (c) verbal description of a and b.
// SKIPPED: none.
