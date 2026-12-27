// Self-check for mock exam 2, paper 899271 Chapter 1 (site/mock/m271-2.html).
// Compile alone together with tools/verify/Unit4.cs (Nullable off, ImplicitUsings off).
// Every Expect = one concrete value CLAIMED by the question text or the solution (return values,
// traces, list/queue/stack contents after a method). Code is copied as in the solution.
// Printing helpers: list "Lina(95) -> Omar(88) -> null" (page shows the same with →),
// queue head first "Wash(3), Cook(7), ...", stack TOP first "4, 3, 2, 1".
using System;
using System.IO;
using Unit4.CollectionsLib;

// ============================================================================
// Q1: Student / Course (sorted chain inside a class) + Shrink trace
// ============================================================================
namespace M271_2_Q1
{
public class Student
{
    private string name;
    private int grade;
    public Student(string name, int grade) { this.name = name; this.grade = grade; }
    public string GetName() { return this.name; }
    public int GetGrade() { return this.grade; }
}

public class Course
{
    private Node<Student> first;
    public Course() { this.first = null; }
    public Node<Student> GetFirst() { return this.first; }

    // part a
    public void Insert(Student s)
    {
        Node<Student> n = new Node<Student>(s);
        if (this.first == null || s.GetGrade() > this.first.GetValue().GetGrade())
        {
            n.SetNext(this.first);
            this.first = n;
            return;
        }
        Node<Student> pos = this.first;
        while (pos.HasNext() && pos.GetNext().GetValue().GetGrade() >= s.GetGrade())
            pos = pos.GetNext();
        n.SetNext(pos.GetNext());
        pos.SetNext(n);
    }

    // part b
    public int RankOf(string name)
    {
        int pos = 0;
        int rank = 0;
        int prev = -1;
        Node<Student> p = this.first;
        while (p != null)
        {
            pos++;
            int g = p.GetValue().GetGrade();
            if (g != prev)
            {
                rank = pos;
                prev = g;
            }
            if (p.GetValue().GetName() == name)
                return rank;
            p = p.GetNext();
        }
        return -1;
    }
}

public static class Code
{
    // part c
    public static void Shrink(Node<int> lst)
    {
        Node<int> pos = lst;
        while (pos != null && pos.HasNext())
        {
            if (pos.GetValue() == pos.GetNext().GetValue())
            {
                pos.SetValue(pos.GetValue() * 2);
                pos.SetNext(pos.GetNext().GetNext());
            }
            else
                pos = pos.GetNext();
        }
    }
}

    public static class Check
    {
        static string ShowS(Node<Student> lst)
        {
            string s = "";
            for (Node<Student> p = lst; p != null; p = p.GetNext())
                s += p.GetValue().GetName() + "(" + p.GetValue().GetGrade() + ") -> ";
            return s + "null";
        }

        static string ShowI(Node<int> lst)
        {
            string s = "";
            for (Node<int> p = lst; p != null; p = p.GetNext())
                s += p.GetValue() + " -> ";
            return s + "null";
        }

        static Node<int> Build(int[] vals)
        {
            Node<int> head = null;
            for (int i = vals.Length - 1; i >= 0; i--)
                head = new Node<int>(vals[i], head);
            return head;
        }

        public static void Run()
        {
            // the given course c (built with Insert; the question shows the resulting chain)
            Course c = new Course();
            c.Insert(new Student("Lina", 95));
            c.Insert(new Student("Omar", 88));
            c.Insert(new Student("Sami", 88));
            c.Insert(new Student("Dana", 70));
            MockCheck.T.Expect("Q1 given course c", () => Console.WriteLine(ShowS(c.GetFirst())),
                "Lina(95) -> Omar(88) -> Sami(88) -> Dana(70) -> null");
            // a
            MockCheck.T.Expect("Q1a Insert Rami(88), Huda(99), Adam(60)", () =>
            {
                c.Insert(new Student("Rami", 88));
                c.Insert(new Student("Huda", 99));
                c.Insert(new Student("Adam", 60));
                Console.WriteLine(ShowS(c.GetFirst()));
            }, "Huda(99) -> Lina(95) -> Omar(88) -> Sami(88) -> Rami(88) -> Dana(70) -> Adam(60) -> null");
            Course empty = new Course();
            MockCheck.T.Expect("Q1a Insert into empty course", () => { empty.Insert(new Student("Solo", 50)); Console.WriteLine(ShowS(empty.GetFirst())); },
                "Solo(50) -> null");
            // b (question example + solution check line)
            MockCheck.T.Expect("Q1b RankOf(Huda)", () => Console.WriteLine(c.RankOf("Huda")), "1");
            MockCheck.T.Expect("Q1b RankOf(Lina)", () => Console.WriteLine(c.RankOf("Lina")), "2");
            MockCheck.T.Expect("Q1b RankOf(Omar)", () => Console.WriteLine(c.RankOf("Omar")), "3");
            MockCheck.T.Expect("Q1b RankOf(Sami)", () => Console.WriteLine(c.RankOf("Sami")), "3");
            MockCheck.T.Expect("Q1b RankOf(Rami)", () => Console.WriteLine(c.RankOf("Rami")), "3");
            MockCheck.T.Expect("Q1b RankOf(Dana)", () => Console.WriteLine(c.RankOf("Dana")), "6");
            MockCheck.T.Expect("Q1b RankOf(Adam)", () => Console.WriteLine(c.RankOf("Adam")), "7");
            MockCheck.T.Expect("Q1b RankOf(Zaid)", () => Console.WriteLine(c.RankOf("Zaid")), "-1");
            // c(1) + trace intermediate states
            Node<int> l1 = Build(new int[] { 3, 3, 6, 5, 5, 5, 2 });
            MockCheck.T.Expect("Q1c(1) Shrink(3,3,6,5,5,5,2)", () => { Code.Shrink(l1); Console.WriteLine(ShowI(l1)); },
                "12 -> 10 -> 5 -> 2 -> null");
            Node<int> t1 = Build(new int[] { 6, 6, 5, 5, 5, 2 });   // state after the first merge, pos at head
            MockCheck.T.Expect("Q1c(1) trace row 2: Shrink(6,6,5,5,5,2)", () => { Code.Shrink(t1); Console.WriteLine(ShowI(t1)); },
                "12 -> 10 -> 5 -> 2 -> null");
            // c(2)
            Node<int> l2 = Build(new int[] { 2, 2, 4, 8 });
            MockCheck.T.Expect("Q1c(2) Shrink(2,2,4,8)", () => { Code.Shrink(l2); Console.WriteLine(ShowI(l2)); }, "16 -> null");
        }
    }
}

// ============================================================================
// Q2: Job queue (MaxPrio, MoveMaxToHead) + Secret stack trace
// ============================================================================
namespace M271_2_Q2
{
public class Job
{
    private string name;
    private int prio;
    public Job(string name, int prio) { this.name = name; this.prio = prio; }
    public string GetName() { return this.name; }
    public int GetPrio() { return this.prio; }
}

public static class Code
{
    // part a
    public static Job MaxPrio(Queue<Job> q)
    {
        Queue<Job> tmp = new Queue<Job>();
        Job best = q.Head();
        while (!q.IsEmpty())
        {
            Job j = q.Remove();
            if (j.GetPrio() > best.GetPrio())
                best = j;
            tmp.Insert(j);
        }
        while (!tmp.IsEmpty())
            q.Insert(tmp.Remove());
        return best;
    }

    // part b
    public static void MoveMaxToHead(Queue<Job> q)
    {
        Job m = MaxPrio(q);
        Queue<Job> tmp = new Queue<Job>();
        while (!q.IsEmpty())
        {
            Job j = q.Remove();
            if (j != m)
                tmp.Insert(j);
        }
        q.Insert(m);
        while (!tmp.IsEmpty())
            q.Insert(tmp.Remove());
    }

    // part c
    public static int Secret(Stack<int> s)
    {
        Stack<int> t = new Stack<int>();
        int count = 0;
        while (!s.IsEmpty())
        {
            int x = s.Pop();
            while (!t.IsEmpty() && t.Top() < x)
            {
                s.Push(t.Pop());
                count++;
            }
            t.Push(x);
        }
        while (!t.IsEmpty())
            s.Push(t.Pop());
        return count;
    }
}

    public static class Check
    {
        static string ShowQ(Queue<Job> q)
        {
            Queue<Job> tmp = new Queue<Job>();
            string s = "";
            while (!q.IsEmpty())
            {
                Job j = q.Remove();
                s += (s == "" ? "" : ", ") + j.GetName() + "(" + j.GetPrio() + ")";
                tmp.Insert(j);
            }
            while (!tmp.IsEmpty()) q.Insert(tmp.Remove());
            return s;
        }

        // top first; restores the stack
        static string ShowSt(Stack<int> st)
        {
            Stack<int> tmp = new Stack<int>();
            string s = "";
            while (!st.IsEmpty())
            {
                int v = st.Pop();
                s += (s == "" ? "" : ", ") + v;
                tmp.Push(v);
            }
            while (!tmp.IsEmpty()) st.Push(tmp.Pop());
            return s == "" ? "empty" : s;
        }

        // builds a stack from values written TOP first
        static Stack<int> StackTopFirst(int[] topFirst)
        {
            Stack<int> st = new Stack<int>();
            for (int i = topFirst.Length - 1; i >= 0; i--)
                st.Push(topFirst[i]);
            return st;
        }

        public static void Run()
        {
            Queue<Job> q = new Queue<Job>();
            q.Insert(new Job("Wash", 3));
            q.Insert(new Job("Cook", 7));
            q.Insert(new Job("Read", 2));
            q.Insert(new Job("Shop", 7));
            q.Insert(new Job("Call", 5));
            MockCheck.T.Expect("Q2 given queue q", () => Console.WriteLine(ShowQ(q)), "Wash(3), Cook(7), Read(2), Shop(7), Call(5)");
            // a
            MockCheck.T.Expect("Q2a MaxPrio(q)", () => { Job m = Code.MaxPrio(q); Console.WriteLine(m.GetName() + "(" + m.GetPrio() + ")"); }, "Cook(7)");
            MockCheck.T.Expect("Q2a q unchanged after MaxPrio", () => Console.WriteLine(ShowQ(q)), "Wash(3), Cook(7), Read(2), Shop(7), Call(5)");
            // b
            MockCheck.T.Expect("Q2b MoveMaxToHead(q)", () => { Code.MoveMaxToHead(q); Console.WriteLine(ShowQ(q)); },
                "Cook(7), Wash(3), Read(2), Shop(7), Call(5)");
            MockCheck.T.Expect("Q2b second MoveMaxToHead(q) changes nothing", () => { Code.MoveMaxToHead(q); Console.WriteLine(ShowQ(q)); },
                "Cook(7), Wash(3), Read(2), Shop(7), Call(5)");
            // c(1)
            Stack<int> s = StackTopFirst(new int[] { 3, 1, 4, 2 });
            MockCheck.T.Expect("Q2c given stack s (top first)", () => Console.WriteLine(ShowSt(s)), "3, 1, 4, 2");
            MockCheck.T.Expect("Q2c(1) Secret(s)", () => Console.WriteLine(Code.Secret(s)), "3");
            MockCheck.T.Expect("Q2c(1) s after Secret (top first)", () => Console.WriteLine(ShowSt(s)), "4, 3, 2, 1");
            // c(3): best case = already sorted (the result above) -> 0; worst-case example top-first 1,2,3,4 -> 6
            MockCheck.T.Expect("Q2c(3) Secret on sorted result returns 0", () => Console.WriteLine(Code.Secret(s)), "0");
            Stack<int> w = StackTopFirst(new int[] { 1, 2, 3, 4 });
            MockCheck.T.Expect("Q2c(3) worst case (top) 1,2,3,4 returns 6", () => Console.WriteLine(Code.Secret(w)), "6");
        }
    }
}

// ============================================================================
// Q3: binary tree Go(t, k) + Leaves
// ============================================================================
namespace M271_2_Q3
{
public static class Code
{
    // part a
    public static int Go(BinNode<int> t, int k)
    {
        if (t == null)
            return 0;
        if (t.GetValue() > k)
            return 1 + Go(t.GetLeft(), t.GetValue()) + Go(t.GetRight(), t.GetValue());
        return Go(t.GetLeft(), k) + Go(t.GetRight(), k);
    }

    // part b
    public static Queue<int> Leaves(BinNode<int> t)
    {
        Queue<int> q = new Queue<int>();
        AddLeaves(t, q);
        return q;
    }

    public static void AddLeaves(BinNode<int> t, Queue<int> q)
    {
        if (t == null)
            return;
        if (!t.HasLeft() && !t.HasRight())
        {
            q.Insert(t.GetValue());
            return;
        }
        AddLeaves(t.GetLeft(), q);
        AddLeaves(t.GetRight(), q);
    }
}

    public static class Check
    {
        static BinNode<int> L(int v) { return new BinNode<int>(v); }

        static string ShowQ(Queue<int> q)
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
            //            6
            //         /     \
            //        4       9
            //       / \     / \
            //      8   2   7   11
            //     /         \
            //    10          3
            BinNode<int> n8 = new BinNode<int>(L(10), 8, null);
            BinNode<int> n4 = new BinNode<int>(n8, 4, L(2));
            BinNode<int> n7 = new BinNode<int>(null, 7, L(3));
            BinNode<int> n9 = new BinNode<int>(n7, 9, L(11));
            BinNode<int> root = new BinNode<int>(n4, 6, n9);

            // a(1) trace rows
            MockCheck.T.Expect("Q3a(1) trace Go(10,8)", () => Console.WriteLine(Code.Go(n8.GetLeft(), 8)), "1");
            MockCheck.T.Expect("Q3a(1) trace Go(8,6)", () => Console.WriteLine(Code.Go(n8, 6)), "2");
            MockCheck.T.Expect("Q3a(1) trace Go(2,6)", () => Console.WriteLine(Code.Go(n4.GetRight(), 6)), "0");
            MockCheck.T.Expect("Q3a(1) trace Go(4,6)", () => Console.WriteLine(Code.Go(n4, 6)), "2");
            MockCheck.T.Expect("Q3a(1) trace Go(3,9)", () => Console.WriteLine(Code.Go(n7.GetRight(), 9)), "0");
            MockCheck.T.Expect("Q3a(1) trace Go(7,9)", () => Console.WriteLine(Code.Go(n7, 9)), "0");
            MockCheck.T.Expect("Q3a(1) trace Go(11,9)", () => Console.WriteLine(Code.Go(n9.GetRight(), 9)), "1");
            MockCheck.T.Expect("Q3a(1) trace Go(9,6)", () => Console.WriteLine(Code.Go(n9, 6)), "2");
            MockCheck.T.Expect("Q3a(1) Go(root,0)", () => Console.WriteLine(Code.Go(root, 0)), "5");
            // a(2)
            MockCheck.T.Expect("Q3a(2) Go(root,8)", () => Console.WriteLine(Code.Go(root, 8)), "3");
            MockCheck.T.Expect("Q3a(2) sub-step Go(8,8) (8 > 8 false, only 10 counted)", () => Console.WriteLine(Code.Go(n8, 8)), "1");
            // b
            MockCheck.T.Expect("Q3b Leaves(root)", () => Console.WriteLine(ShowQ(Code.Leaves(root))), "10, 2, 3, 11");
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
            T.Section("M271-2 Q1", M271_2_Q1.Check.Run);
            T.Section("M271-2 Q2", M271_2_Q2.Check.Run);
            T.Section("M271-2 Q3", M271_2_Q3.Check.Run);
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("SUMMARY m271-2.cs: " + T.Passed + " passed, " + T.Failed + " failed (expected 36 checks)");
        }
    }
}

// NOT CHECKED (no runnable claim): complexity answers (O(n), O(n^2)) and the "what does it do" sentences;
// grading-key wording. The O(n^2) worst-case example IS checked (returns 6 = 4*3/2).
