// Self-check for mock exam 1, paper 899271 Chapter 1 (site/mock/m271-1.html).
// Compile alone together with tools/verify/Unit4.cs (Nullable off, ImplicitUsings off).
// Every Expect = one concrete value CLAIMED by the question text or the solution (return values,
// traces, list/queue contents after a method). Code is copied as in the solution.
// Lists/queues are printed with helpers: list "A(200) -> B(150) -> null" (page shows the same with →),
// queue head first "11R, 12U, ..." , empty queue/list "empty" / "null".
using System;
using System.IO;
using Unit4.CollectionsLib;

// ============================================================================
// Q1: Song / Playlist (chain inside a class)
// ============================================================================
namespace M271_1_Q1
{
public class Song
{
    private string title;
    private int sec;
    public Song(string title, int sec) { this.title = title; this.sec = sec; }
    public string GetTitle() { return this.title; }
    public int GetSec() { return this.sec; }
}

public class Playlist
{
    private Node<Song> first;
    public Playlist() { this.first = null; }
    public Node<Song> GetFirst() { return this.first; }

    // given in the question (no implementation required from the student)
    public void AddLast(Song s)
    {
        Node<Song> n = new Node<Song>(s);
        if (this.first == null) { this.first = n; return; }
        Node<Song> pos = this.first;
        while (pos.HasNext()) pos = pos.GetNext();
        pos.SetNext(n);
    }

    // part a
    public int CountLonger(int limit)
    {
        int count = 0;
        Node<Song> pos = this.first;
        while (pos != null)
        {
            if (pos.GetValue().GetSec() > limit)
                count++;
            pos = pos.GetNext();
        }
        return count;
    }

    // part b
    public void RemoveLonger(int limit)
    {
        while (this.first != null && this.first.GetValue().GetSec() > limit)
            this.first = this.first.GetNext();
        if (this.first == null)
            return;
        Node<Song> pos = this.first;
        while (pos.HasNext())
        {
            if (pos.GetNext().GetValue().GetSec() > limit)
                pos.SetNext(pos.GetNext().GetNext());
            else
                pos = pos.GetNext();
        }
    }
}

public static class Code
{
    // part c
    public static int Mystery(Node<Song> lst)
    {
        int best = 0;
        int cur = 0;
        Node<Song> pos = lst;
        while (pos != null)
        {
            if (pos.GetValue().GetSec() < 240)
            {
                cur = cur + pos.GetValue().GetSec();
                if (cur > best)
                    best = cur;
            }
            else
                cur = 0;
            pos = pos.GetNext();
        }
        return best;
    }
}

    public static class Check
    {
        static Playlist MakeP()
        {
            Playlist p = new Playlist();
            p.AddLast(new Song("A", 200));
            p.AddLast(new Song("B", 150));
            p.AddLast(new Song("C", 340));
            p.AddLast(new Song("D", 120));
            p.AddLast(new Song("E", 90));
            p.AddLast(new Song("F", 260));
            p.AddLast(new Song("G", 180));
            return p;
        }

        static string Show(Node<Song> lst)
        {
            string s = "";
            for (Node<Song> pos = lst; pos != null; pos = pos.GetNext())
                s += pos.GetValue().GetTitle() + "(" + pos.GetValue().GetSec() + ") -> ";
            return s + "null";
        }

        public static void Run()
        {
            Playlist p = MakeP();
            MockCheck.T.Expect("Q1 given list p", () => Console.WriteLine(Show(p.GetFirst())),
                "A(200) -> B(150) -> C(340) -> D(120) -> E(90) -> F(260) -> G(180) -> null");
            // a
            MockCheck.T.Expect("Q1a p.CountLonger(190)", () => Console.WriteLine(p.CountLonger(190)), "3");
            MockCheck.T.Expect("Q1a p.CountLonger(400)", () => Console.WriteLine(p.CountLonger(400)), "0");
            // c (on the ORIGINAL p, before part b)
            MockCheck.T.Expect("Q1c(1) Mystery(p.GetFirst())", () => Console.WriteLine(Code.Mystery(p.GetFirst())), "350");
            // b example 1
            MockCheck.T.Expect("Q1b ex1 p.RemoveLonger(250)", () => { p.RemoveLonger(250); Console.WriteLine(Show(p.GetFirst())); },
                "A(200) -> B(150) -> D(120) -> E(90) -> G(180) -> null");
            // b example 2 (head removed)
            Playlist x = new Playlist();
            x.AddLast(new Song("X", 500));
            x.AddLast(new Song("Y", 100));
            x.AddLast(new Song("Z", 600));
            MockCheck.T.Expect("Q1b ex2 RemoveLonger(300)", () => { x.RemoveLonger(300); Console.WriteLine(Show(x.GetFirst())); },
                "Y(100) -> null");
            // b solution note: RemoveLonger(50) on the original p empties it
            Playlist p2 = MakeP();
            MockCheck.T.Expect("Q1b note RemoveLonger(50) empties p", () => { p2.RemoveLonger(50); Console.WriteLine(p2.GetFirst() == null); },
                "True");
        }
    }
}

// ============================================================================
// Q2: Ticket queue (keep original) + Mix trace (stack + queue)
// ============================================================================
namespace M271_1_Q2
{
public class Ticket
{
    private int num;
    private char kind;
    public Ticket(int num, char kind) { this.num = num; this.kind = kind; }
    public int GetNum() { return this.num; }
    public char GetKind() { return this.kind; }
}

public static class Code
{
    // part a
    public static int CountKind(Queue<Ticket> q, char k)
    {
        Queue<Ticket> tmp = new Queue<Ticket>();
        int count = 0;
        while (!q.IsEmpty())
        {
            Ticket t = q.Remove();
            if (t.GetKind() == k)
                count++;
            tmp.Insert(t);
        }
        while (!tmp.IsEmpty())
            q.Insert(tmp.Remove());
        return count;
    }

    // part b
    public static Queue<Ticket> Reorder(Queue<Ticket> q)
    {
        Queue<Ticket> res = new Queue<Ticket>();
        Queue<Ticket> regular = new Queue<Ticket>();
        Queue<Ticket> tmp = new Queue<Ticket>();
        while (!q.IsEmpty())
        {
            Ticket t = q.Remove();
            tmp.Insert(t);
            if (t.GetKind() == 'U')
                res.Insert(t);
            else
                regular.Insert(t);
        }
        while (!tmp.IsEmpty())
            q.Insert(tmp.Remove());
        while (!regular.IsEmpty())
            res.Insert(regular.Remove());
        return res;
    }

    // part c
    public static Queue<int> Mix(Queue<int> q)
    {
        Stack<int> s = new Stack<int>();
        Queue<int> res = new Queue<int>();
        while (!q.IsEmpty())
        {
            int x = q.Remove();
            if (!s.IsEmpty() && s.Top() > x)
                res.Insert(s.Pop());
            s.Push(x);
        }
        while (!s.IsEmpty())
            res.Insert(s.Pop());
        return res;
    }
}

    public static class Check
    {
        // prints the queue head first and restores it
        static string ShowT(Queue<Ticket> q)
        {
            Queue<Ticket> tmp = new Queue<Ticket>();
            string s = "";
            while (!q.IsEmpty())
            {
                Ticket t = q.Remove();
                s += (s == "" ? "" : ", ") + t.GetNum() + t.GetKind();
                tmp.Insert(t);
            }
            while (!tmp.IsEmpty()) q.Insert(tmp.Remove());
            return s == "" ? "empty" : s;
        }

        static string ShowI(Queue<int> q)
        {
            Queue<int> tmp = new Queue<int>();
            string s = "";
            while (!q.IsEmpty())
            {
                int v = q.Remove();
                s += (s == "" ? "" : ", ") + v;
                tmp.Insert(v);
            }
            while (!tmp.IsEmpty()) q.Insert(tmp.Remove());
            return s == "" ? "empty" : s;
        }

        public static void Run()
        {
            Queue<Ticket> q = new Queue<Ticket>();
            q.Insert(new Ticket(11, 'R'));
            q.Insert(new Ticket(12, 'U'));
            q.Insert(new Ticket(13, 'R'));
            q.Insert(new Ticket(14, 'R'));
            q.Insert(new Ticket(15, 'U'));
            q.Insert(new Ticket(16, 'R'));
            MockCheck.T.Expect("Q2 given queue q", () => Console.WriteLine(ShowT(q)), "11R, 12U, 13R, 14R, 15U, 16R");
            // a
            MockCheck.T.Expect("Q2a CountKind(q,'R')", () => Console.WriteLine(Code.CountKind(q, 'R')), "4");
            MockCheck.T.Expect("Q2a CountKind(q,'U')", () => Console.WriteLine(Code.CountKind(q, 'U')), "2");
            MockCheck.T.Expect("Q2a q unchanged after CountKind", () => Console.WriteLine(ShowT(q)), "11R, 12U, 13R, 14R, 15U, 16R");
            // b
            Queue<Ticket> r = null;
            MockCheck.T.Expect("Q2b Reorder(q) result", () => { r = Code.Reorder(q); Console.WriteLine(ShowT(r)); },
                "12U, 15U, 11R, 13R, 14R, 16R");
            MockCheck.T.Expect("Q2b q unchanged after Reorder", () => Console.WriteLine(ShowT(q)), "11R, 12U, 13R, 14R, 15U, 16R");
            // c
            Queue<int> nums = new Queue<int>();
            int[] vals = { 4, 7, 2, 9, 5, 1 };
            foreach (int v in vals) nums.Insert(v);
            Queue<int> res = null;
            MockCheck.T.Expect("Q2c(1) Mix(nums) result", () => { res = Code.Mix(nums); Console.WriteLine(ShowI(res)); }, "7, 9, 5, 1, 2, 4");
            MockCheck.T.Expect("Q2c(1) nums after Mix is empty", () => Console.WriteLine(nums.IsEmpty()), "True");
        }
    }
}

// ============================================================================
// Q3: binary tree What(t, lvl) + CountBigger
// ============================================================================
namespace M271_1_Q3
{
public static class Code
{
    // part a
    public static int What(BinNode<int> t, int lvl)
    {
        if (t == null)
            return 0;
        int s = What(t.GetLeft(), lvl + 1) + What(t.GetRight(), lvl + 1);
        if (lvl % 2 == 0)
            return s + t.GetValue();
        return s - t.GetValue();
    }

    // part b
    public static int CountBigger(BinNode<int> t)
    {
        if (t == null)
            return 0;
        int c = 0;
        if (t.HasLeft() && t.GetLeft().GetValue() > t.GetValue())
            c++;
        if (t.HasRight() && t.GetRight().GetValue() > t.GetValue())
            c++;
        return c + CountBigger(t.GetLeft()) + CountBigger(t.GetRight());
    }
}

    public static class Check
    {
        static BinNode<int> L(int v) { return new BinNode<int>(v); }

        public static void Run()
        {
            //          5
            //       /     \
            //     12       -4
            //    /  \        \
            //   7   -2        9
            //       / \        \
            //      3   6       -8
            BinNode<int> n12 = new BinNode<int>(L(7), 12, new BinNode<int>(L(3), -2, L(6)));
            BinNode<int> n9 = new BinNode<int>(null, 9, L(-8));
            BinNode<int> nm4 = new BinNode<int>(null, -4, n9);
            BinNode<int> root = new BinNode<int>(n12, 5, nm4);

            BinNode<int> nm2 = n12.GetRight();
            // trace table rows (sub-results)
            MockCheck.T.Expect("Q3a(1) trace What(7,2)", () => Console.WriteLine(Code.What(n12.GetLeft(), 2)), "7");
            MockCheck.T.Expect("Q3a(1) trace What(3,3)", () => Console.WriteLine(Code.What(nm2.GetLeft(), 3)), "-3");
            MockCheck.T.Expect("Q3a(1) trace What(6,3)", () => Console.WriteLine(Code.What(nm2.GetRight(), 3)), "-6");
            MockCheck.T.Expect("Q3a(1) trace What(-2,2)", () => Console.WriteLine(Code.What(nm2, 2)), "-11");
            MockCheck.T.Expect("Q3a(1) trace What(12,1)", () => Console.WriteLine(Code.What(n12, 1)), "-16");
            MockCheck.T.Expect("Q3a(1) trace What(-8,3)", () => Console.WriteLine(Code.What(n9.GetRight(), 3)), "8");
            MockCheck.T.Expect("Q3a(1) trace What(9,2)", () => Console.WriteLine(Code.What(n9, 2)), "17");
            MockCheck.T.Expect("Q3a(1) trace What(-4,1)", () => Console.WriteLine(Code.What(nm4, 1)), "21");
            MockCheck.T.Expect("Q3a(1) What(root,0)", () => Console.WriteLine(Code.What(root, 0)), "10");
            // a(2) check: even levels 19, odd levels 9
            MockCheck.T.Expect("Q3a(2) even-level sum", () => Console.WriteLine(5 + 7 + (-2) + 9), "19");
            MockCheck.T.Expect("Q3a(2) odd-level sum", () => Console.WriteLine(12 + (-4) + 3 + 6 + (-8)), "9");
            // a(3)
            MockCheck.T.Expect("Q3a(3) What(root,1)", () => Console.WriteLine(Code.What(root, 1)), "-10");
            // b
            MockCheck.T.Expect("Q3b CountBigger(root)", () => Console.WriteLine(Code.CountBigger(root)), "4");
        }
    }
}

// ============================================================================
// Test harness
// ============================================================================
namespace MockCheck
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
            T.Section("M271-1 Q1", M271_1_Q1.Check.Run);
            T.Section("M271-1 Q2", M271_1_Q2.Check.Run);
            T.Section("M271-1 Q3", M271_1_Q3.Check.Run);
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("SUMMARY m271-1.cs: " + T.Passed + " passed, " + T.Failed + " failed (expected 28 checks)");
        }
    }
}

// NOT CHECKED (no runnable claim): complexity answers (O(n)) and the "what does it do" sentences;
// grading-key wording. Q3 a(2) is checked by the two level sums above.
