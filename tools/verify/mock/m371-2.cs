// Self-check for mock exam site/mock/m371-2.html (paper 899371, mock 2).
// Run:  pwsh tools/verify/run.ps1 tools/verify/mock/m371-2.cs
// Every Expect = one output line / return value / trace row CLAIMED by the question text or the solution.
// Solution code is copied as in the solution boxes (static methods wrapped in a class "Sol").
// Labels: "Q<n>" = question n, "(a)/(b)/(c)/(d)" = part.
using System;
using System.IO;

// ============================================================================
// Q1: trace on a string
// ============================================================================
namespace M2_Q1
{
    public static class Sol
    {
        // the snippet from the question, with the first line replaced by a parameter
        public static void Snippet(string s)
        {
            string r = "";
            int count = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s.IndexOf(s[i]) == i)
                    r = r + s[i];
                else
                    count++;
            }
            Console.WriteLine(r + " " + count);
        }

        // same snippet, printing one trace-table row (i s[i] IndexOf r count) per iteration
        public static void Traced(string s)
        {
            string r = "";
            int count = 0;
            for (int i = 0; i < s.Length; i++)
            {
                int idx = s.IndexOf(s[i]);
                if (s.IndexOf(s[i]) == i)
                    r = r + s[i];
                else
                    count++;
                Console.WriteLine(i + " " + s[i] + " " + idx + " " + r + " " + count);
            }
        }
    }

    public static class Check
    {
        public static void Run()
        {
            OopCheck.T.Expect("M2 Q1 (a) trace rows", () => Sol.Traced("COCONUT"),
                "0 C 0 C 0\n1 O 1 CO 0\n2 C 0 CO 1\n3 O 1 CO 2\n4 N 4 CON 2\n5 U 5 CONU 2\n6 T 6 CONUT 2");
            OopCheck.T.Expect("M2 Q1 (a) output", () => Sol.Snippet("COCONUT"), "CONUT 2");
            OopCheck.T.Expect("M2 Q1 (b) XYZXYZ", () => Sol.Snippet("XYZXYZ"), "XYZ 3");
            OopCheck.T.Expect("M2 Q1 (b) XXXXYZ", () => Sol.Snippet("XXXXYZ"), "XYZ 3");
            OopCheck.T.Expect("M2 Q1 (b) XYYZZX", () => Sol.Snippet("XYYZZX"), "XYZ 3");
            OopCheck.T.Expect("M2 Q1 (b) XYZZZZ", () => Sol.Snippet("XYZZZZ"), "XYZ 3");
            OopCheck.T.Expect("M2 Q1 (b) wrong YXZXYZ", () => Sol.Snippet("YXZXYZ"), "YXZ 3");
            OopCheck.T.Expect("M2 Q1 (c) AAAA", () => Sol.Snippet("AAAA"), "A 3");
        }
    }
}

// ============================================================================
// Q2: word-chain game (string[])
// ============================================================================
namespace M2_Q2
{
    public static class Sol
    {
        public static bool Links(string a, string b)
        {
            string x = a.ToLower();
            string y = b.ToLower();
            return x[x.Length - 1] == y[0];
        }

        public static int Score(string[] words)
        {
            int i = 1;
            while (i < words.Length && Links(words[i - 1], words[i]))
                i++;
            return i;
        }

        public static int Loser(string[] words, int players)
        {
            for (int i = 1; i < words.Length; i++)
            {
                bool bad = !Links(words[i - 1], words[i]);
                for (int j = 0; j < i; j++)
                {
                    if (words[j].ToLower() == words[i].ToLower())
                        bad = true;
                }
                if (bad)
                    return i % players;      // word i is said by player i % players
            }
            return -1;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            string[] sun = { "Sun", "Nest", "Tree", "Bus" };
            string[] eight = { "apple", "egg", "goat", "tiger", "rabbit", "tea", "apple", "eel" };
            OopCheck.T.Expect("M2 Q2 (a) Links(Sun, Nest)", () => Console.WriteLine(Sol.Links("Sun", "Nest")), "True");
            OopCheck.T.Expect("M2 Q2 sol 'n' != 'N'", () => Console.WriteLine('n' == 'N'), "False");
            OopCheck.T.Expect("M2 Q2 (b) Score(Sun..Bus)", () => Console.WriteLine(Sol.Score(sun)), "3");
            OopCheck.T.Expect("M2 Q2 (c) Loser(eight, 3)", () => Console.WriteLine(Sol.Loser(eight, 3)), "0");
            OopCheck.T.Expect("M2 Q2 sol Score(eight)", () => Console.WriteLine(Sol.Score(eight)), "8");
            OopCheck.T.Expect("M2 Q2 sol Loser(Sun..Bus, 2)", () => Console.WriteLine(Sol.Loser(sun, 2)), "1");
            OopCheck.T.Expect("M2 Q2 sol Loser(Owl..LION, 2)", () => Console.WriteLine(Sol.Loser(new string[] { "Owl", "Lion", "Nail", "LION" }, 2)), "1");
            OopCheck.T.Expect("M2 Q2 sol Loser(Sun..Egg, 3)", () => Console.WriteLine(Sol.Loser(new string[] { "Sun", "Nest", "Tree", "Egg" }, 3)), "-1");
        }
    }
}

// ============================================================================
// Q3: check digit
// ============================================================================
namespace M2_Q3
{
    public static class Sol
    {
        public static int CheckDigit(int n)
        {
            int sum = 0;
            int w = 2;                 // weight of the current digit: 2, 1, 2, 1, ...
            while (n > 0)
            {
                int p = (n % 10) * w;
                if (p > 9)
                    p = p - 9;
                sum += p;
                if (w == 2)
                    w = 1;
                else
                    w = 2;
                n = n / 10;
            }
            return (10 - sum % 10) % 10;
        }

        public static bool IsValid(int id)
        {
            return id % 10 == CheckDigit(id / 10);
        }

        public static int CountValid(int low, int high)
        {
            int count = 0;
            for (int id = low; id <= high; id++)
            {
                if (IsValid(id))
                    count++;
            }
            return count;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            OopCheck.T.Expect("M2 Q3 (a) CheckDigit(4567)", () => Console.WriteLine(Sol.CheckDigit(4567)), "4");
            OopCheck.T.Expect("M2 Q3 text 4567 sum 5+6+1+4", () => Console.WriteLine((14 - 9) + 6 + (10 - 9) + 4), "16");
            OopCheck.T.Expect("M2 Q3 (a) CheckDigit(12)", () => Console.WriteLine(Sol.CheckDigit(12)), "5");
            OopCheck.T.Expect("M2 Q3 (a) CheckDigit(19)", () => Console.WriteLine(Sol.CheckDigit(19)), "0");
            OopCheck.T.Expect("M2 Q3 sol 19 without outer %10 would be 10", () => Console.WriteLine(10 - ((18 - 9) + 1) % 10), "10");
            OopCheck.T.Expect("M2 Q3 (b) IsValid(45674)", () => Console.WriteLine(Sol.IsValid(45674)), "True");
            OopCheck.T.Expect("M2 Q3 (b) IsValid(45675)", () => Console.WriteLine(Sol.IsValid(45675)), "False");
            OopCheck.T.Expect("M2 Q3 (b) IsValid(190)", () => Console.WriteLine(Sol.IsValid(190)), "True");
            OopCheck.T.Expect("M2 Q3 (c) CountValid(100, 199)", () => Console.WriteLine(Sol.CountValid(100, 199)), "10");
        }
    }
}

// ============================================================================
// Q4: Elevator
// ============================================================================
namespace M2_Q4
{
public class Elevator
{
    private int top;
    private int capacity;
    private int floor;
    private int load;
    private int traveled;

    // (a)
    public Elevator(int top, int capacity)
    {
        this.top = top;
        this.capacity = capacity;
        this.floor = 0;
        this.load = 0;
        this.traveled = 0;
    }

    public int GetTop() { return this.top; }
    public int GetCapacity() { return this.capacity; }
    public int GetFloor() { return this.floor; }
    public int GetLoad() { return this.load; }
    public int GetTraveled() { return this.traveled; }

    // (b)
    public int Enter(int k)
    {
        if (this.load + k <= this.capacity)
        {
            this.load += k;
            return 0;
        }
        int left = this.load + k - this.capacity;
        this.load = this.capacity;
        return left;
    }

    // (c)
    public int MoveTo(int target)
    {
        if (target < 0 || target > this.top)
            return -1;
        int dist = Math.Abs(target - this.floor);
        this.traveled += dist;
        this.floor = target;
        return dist;
    }
}

    public static class Sol
    {
        // (d) external method (in the class of Main)
        public static int Closest(Elevator[] els, int f)
        {
            int best = -1;
            for (int i = 0; i < els.Length; i++)
            {
                if (els[i].GetLoad() < els[i].GetCapacity())
                {
                    int d = Math.Abs(els[i].GetFloor() - f);
                    if (best == -1 || d < Math.Abs(els[best].GetFloor() - f))
                        best = i;
                }
            }
            return best;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            Elevator e = new Elevator(10, 8);
            OopCheck.T.Expect("M2 Q4 (a) new elevator floor/load/traveled", () => Console.WriteLine(e.GetFloor() + " " + e.GetLoad() + " " + e.GetTraveled()), "0 0 0");
            OopCheck.T.Expect("M2 Q4 example Enter(5)", () => Console.WriteLine(e.Enter(5)), "0");
            OopCheck.T.Expect("M2 Q4 example Enter(6)", () => Console.WriteLine(e.Enter(6)), "3");
            OopCheck.T.Expect("M2 Q4 example full after Enter(6)", () => Console.WriteLine(e.GetLoad()), "8");
            OopCheck.T.Expect("M2 Q4 example MoveTo(7)", () => Console.WriteLine(e.MoveTo(7)), "7");
            OopCheck.T.Expect("M2 Q4 example MoveTo(3)", () => Console.WriteLine(e.MoveTo(3)), "4");
            OopCheck.T.Expect("M2 Q4 example MoveTo(12)", () => Console.WriteLine(e.MoveTo(12)), "-1");
            OopCheck.T.Expect("M2 Q4 example GetFloor()", () => Console.WriteLine(e.GetFloor()), "3");
            OopCheck.T.Expect("M2 Q4 example GetTraveled()", () => Console.WriteLine(e.GetTraveled()), "11");

            Elevator a = new Elevator(10, 8);
            a.Enter(8);
            a.MoveTo(2);
            Elevator b = new Elevator(10, 6);
            b.Enter(1);
            b.MoveTo(9);
            Elevator c = new Elevator(10, 6);
            c.MoveTo(3);
            Elevator[] els = { a, b, c };
            OopCheck.T.Expect("M2 Q4 (d) Closest(els, 2)", () => Console.WriteLine(Sol.Closest(els, 2)), "2");
            OopCheck.T.Expect("M2 Q4 (d) Closest(els, 8)", () => Console.WriteLine(Sol.Closest(els, 8)), "1");
            OopCheck.T.Expect("M2 Q4 (d) Closest(els, 6) tie", () => Console.WriteLine(Sol.Closest(els, 6)), "1");
            OopCheck.T.Expect("M2 Q4 (d) Closest({A}, 6) all full", () => Console.WriteLine(Sol.Closest(new Elevator[] { a }, 6)), "-1");
        }
    }
}

// ============================================================================
// Q5: Runner
// ============================================================================
namespace M2_Q5
{
public class Runner
{
    private string name;
    private int[] laps;     // laps[i] = time of lap i+1 in seconds

    public Runner(string name, int[] laps)
    {
        this.name = name;
        this.laps = laps;
    }
    public string GetName() { return this.name; }
    public int[] GetLaps() { return this.laps; }

    // inside class Runner
    public int Total()                       // (a)
    {
        int sum = 0;
        for (int i = 0; i < this.laps.Length; i++)
            sum += this.laps[i];
        return sum;
    }

    public int BestLap()                     // (b)
    {
        int best = 0;
        for (int i = 1; i < this.laps.Length; i++)
        {
            if (this.laps[i] < this.laps[best])
                best = i;
        }
        return best + 1;                     // lap number = index + 1
    }

    public bool IsSteady(int d)              // (c)
    {
        for (int i = 1; i < this.laps.Length; i++)
        {
            if (Math.Abs(this.laps[i] - this.laps[i - 1]) > d)
                return false;
        }
        return true;
    }
}

    public static class Sol
    {
        // (d) external method (in the class of Main)
        public static void Podium(Runner[] rs)
        {
            int last = 0;                        // total of the runner printed before (0 = none yet)
            for (int place = 1; place <= 3; place++)
            {
                int best = -1;
                for (int i = 0; i < rs.Length; i++)
                {
                    int t = rs[i].Total();
                    if (t > last && (best == -1 || t < rs[best].Total()))
                        best = i;
                }
                Console.WriteLine(rs[best].GetName());
                last = rs[best].Total();
            }
        }
    }

    public static class Check
    {
        public static void Run()
        {
            Runner ali = new Runner("Ali", new int[] { 62, 60, 65, 61 });
            Runner dana = new Runner("Dana", new int[] { 58, 63, 59, 60 });
            Runner fadi = new Runner("Fadi", new int[] { 70, 66, 64, 63 });
            Runner maya = new Runner("Maya", new int[] { 61, 61, 60, 62 });
            OopCheck.T.Expect("M2 Q5 table Total Ali", () => Console.WriteLine(ali.Total()), "248");
            OopCheck.T.Expect("M2 Q5 table Total Dana", () => Console.WriteLine(dana.Total()), "240");
            OopCheck.T.Expect("M2 Q5 table Total Fadi", () => Console.WriteLine(fadi.Total()), "263");
            OopCheck.T.Expect("M2 Q5 table Total Maya", () => Console.WriteLine(maya.Total()), "244");
            OopCheck.T.Expect("M2 Q5 table BestLap Ali", () => Console.WriteLine(ali.BestLap()), "2");
            OopCheck.T.Expect("M2 Q5 table BestLap Dana", () => Console.WriteLine(dana.BestLap()), "1");
            OopCheck.T.Expect("M2 Q5 table BestLap Fadi", () => Console.WriteLine(fadi.BestLap()), "4");
            OopCheck.T.Expect("M2 Q5 table BestLap Maya", () => Console.WriteLine(maya.BestLap()), "3");
            OopCheck.T.Expect("M2 Q5 example Ali IsSteady(4)", () => Console.WriteLine(ali.IsSteady(4)), "False");
            OopCheck.T.Expect("M2 Q5 example Ali IsSteady(5)", () => Console.WriteLine(ali.IsSteady(5)), "True");
            OopCheck.T.Expect("M2 Q5 example Maya IsSteady(2)", () => Console.WriteLine(maya.IsSteady(2)), "True");
            Runner[] rs = { ali, dana, fadi, maya };
            OopCheck.T.Expect("M2 Q5 example Podium", () => Sol.Podium(rs), "Dana\nMaya\nAli");
            OopCheck.T.Expect("M2 Q5 (d) rs unchanged", () => Console.WriteLine(rs[0].GetName() + rs[1].GetName() + rs[2].GetName() + rs[3].GetName()), "AliDanaFadiMaya");
            OopCheck.T.Expect("M2 Q5 sol Maya IsSteady(1)", () => Console.WriteLine(maya.IsSteady(1)), "False");
            OopCheck.T.Expect("M2 Q5 sol Fadi IsSteady(3)", () => Console.WriteLine(fadi.IsSteady(3)), "False");
            OopCheck.T.Expect("M2 Q5 sol BestLap {61,59,59}", () => Console.WriteLine(new Runner("X", new int[] { 61, 59, 59 }).BestLap()), "2");
        }
    }
}

// ============================================================================
// Q6: words in a sentence (string)
// ============================================================================
namespace M2_Q6
{
    public static class Sol
    {
        public static int CountWords(string s)
        {
            int spaces = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == ' ')
                    spaces++;
            }
            return spaces + 1;
        }

        public static string LongestWord(string s)
        {
            string best = "";
            int start = 0;                        // index where the current word starts
            for (int i = 0; i <= s.Length; i++)
            {
                if (i == s.Length || s[i] == ' ')
                {
                    string w = s.Substring(start, i - start);
                    if (w.Length > best.Length)
                        best = w;
                    start = i + 1;
                }
            }
            return best;
        }

        public static string ReverseWords(string s)
        {
            string r = "";
            int start = 0;
            for (int i = 0; i <= s.Length; i++)
            {
                if (i == s.Length || s[i] == ' ')
                {
                    string w = s.Substring(start, i - start);
                    if (r == "")
                        r = w;
                    else
                        r = w + " " + r;          // every new word goes to the FRONT
                    start = i + 1;
                    Console.WriteLine(r);         // CHECK ONLY: prints the trace (not in the solution box)
                }
            }
            return r;
        }

        // exact copy of the solution box (no trace line)
        public static string ReverseWordsExact(string s)
        {
            string r = "";
            int start = 0;
            for (int i = 0; i <= s.Length; i++)
            {
                if (i == s.Length || s[i] == ' ')
                {
                    string w = s.Substring(start, i - start);
                    if (r == "")
                        r = w;
                    else
                        r = w + " " + r;          // every new word goes to the FRONT
                    start = i + 1;
                }
            }
            return r;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            string s = "we read old books today";
            OopCheck.T.Expect("M2 Q6 (a) CountWords", () => Console.WriteLine(Sol.CountWords(s)), "5");
            OopCheck.T.Expect("M2 Q6 (b) LongestWord", () => Console.WriteLine(Sol.LongestWord(s)), "books");
            OopCheck.T.Expect("M2 Q6 (b) LongestWord(a bb cc)", () => Console.WriteLine(Sol.LongestWord("a bb cc")), "bb");
            OopCheck.T.Expect("M2 Q6 (c) ReverseWords", () => Console.WriteLine("[" + Sol.ReverseWordsExact(s) + "]"), "[today books old read we]");
            OopCheck.T.Expect("M2 Q6 (c) ReverseWords(hello)", () => Console.WriteLine("[" + Sol.ReverseWordsExact("hello") + "]"), "[hello]");
            OopCheck.T.Expect("M2 Q6 sol trace of (c)", () => Sol.ReverseWords(s),
                "we\nread we\nold read we\nbooks old read we\ntoday books old read we");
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
            T.Section("M2 Q1", M2_Q1.Check.Run);
            T.Section("M2 Q2", M2_Q2.Check.Run);
            T.Section("M2 Q3", M2_Q3.Check.Run);
            T.Section("M2 Q4", M2_Q4.Check.Run);
            T.Section("M2 Q5", M2_Q5.Check.Run);
            T.Section("M2 Q6", M2_Q6.Check.Run);

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("SUMMARY m371-2.cs: " + T.Passed + " passed, " + T.Failed + " failed (expected 60 checks)");
        }
    }
}

// NOT CHECKED (no concrete runnable claim): grading keys / deductions; Q1 (c)(2) proof is reasoning (the AAAA case IS checked);
// Q3 (c) explanation is reasoning (the value 10 IS checked).
// SKIPPED: none.
