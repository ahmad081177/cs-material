using System;
using Unit4.CollectionsLib;

class Booking { int f, s; public Booking(int f, int s) { this.f = f; this.s = s; } public int GetFlight() { return f; } public int GetSeats() { return s; } }
class Run { int v, l; public Run(int v, int l) { this.v = v; this.l = l; } public int GetValue() { return v; } public int GetLength() { return l; } }

class PP
{
    // D01
    public static int CountEven(int[] a, int i)
    {
        if (i == a.Length) return 0;
        int rest = CountEven(a, i + 1);
        if (a[i] % 2 == 0) return rest + 1;
        return rest;
    }
    public static int SumEven(int[] a, int i)
    {
        if (i == a.Length) return 0;
        int rest = SumEven(a, i + 1);
        if (a[i] % 2 == 0) return rest + a[i];
        return rest;
    }
    // D02
    public static int CountFalls(int n)
    {
        if (n < 10) return 0;
        int last = n % 10, prev = (n / 10) % 10;
        int r = CountFalls(n / 10);
        if (prev > last) r++;
        return r;
    }
    public static bool AllDifferent(int n)
    {
        if (n < 10) return true;
        if ((n % 10) == ((n / 10) % 10)) return false;
        return AllDifferent(n / 10);
    }
    // D03
    public static int AltSum(int[] a, int i)
    {
        if (i == a.Length) return 0;
        if (i % 2 == 0) return a[i] + AltSum(a, i + 1);
        return -a[i] + AltSum(a, i + 1);
    }
    // D04
    public static int RemoveTopRun(Stack<int> s)
    {
        if (s.IsEmpty()) return 0;
        int v = s.Top(), c = 0;
        while (!s.IsEmpty() && s.Top() == v) { s.Pop(); c++; }
        return c;
    }
    // D05
    public static Stack<int> PairSums(Stack<int> s)
    {
        Stack<int> res = new Stack<int>(), tmp = new Stack<int>();
        while (!s.IsEmpty())
        {
            int a = s.Pop(), b = s.Pop();
            res.Push(a + b); tmp.Push(a); tmp.Push(b);
        }
        while (!tmp.IsEmpty()) s.Push(tmp.Pop());
        return res;
    }
    // D06
    public static bool SameStacks(Stack<int> s1, Stack<int> s2)
    {
        Stack<int> t1 = new Stack<int>(), t2 = new Stack<int>();
        bool eq = true;
        while (!s1.IsEmpty() && !s2.IsEmpty())
        {
            int x = s1.Pop(), y = s2.Pop();
            if (x != y) eq = false;
            t1.Push(x); t2.Push(y);
        }
        if (!s1.IsEmpty() || !s2.IsEmpty()) eq = false;
        while (!t1.IsEmpty()) s1.Push(t1.Pop());
        while (!t2.IsEmpty()) s2.Push(t2.Pop());
        return eq;
    }
    public static int CountDiff(Stack<int> s1, Stack<int> s2)
    {
        Stack<int> t1 = new Stack<int>(), t2 = new Stack<int>();
        int d = 0;
        while (!s1.IsEmpty() && !s2.IsEmpty())
        {
            int x = s1.Pop(), y = s2.Pop();
            if (x != y) d++;
            t1.Push(x); t2.Push(y);
        }
        if (!s1.IsEmpty() || !s2.IsEmpty()) d = -1;
        while (!t1.IsEmpty()) s1.Push(t1.Pop());
        while (!t2.IsEmpty()) s2.Push(t2.Pop());
        return d;
    }
    // D07
    public static int CountDrops(Queue<int> q)
    {
        q.Insert(0);
        int prev = q.Remove();
        int count = 0;
        while (prev != 0)
        {
            q.Insert(prev);
            int cur = q.Remove();
            if (cur != 0 && cur < prev) count++;
            prev = cur;
        }
        return count;
    }
    // D08
    public static bool HasAdjacentSum(Queue<int> q, int target)
    {
        if (q.IsEmpty()) return false;
        int prev = q.Remove();
        while (!q.IsEmpty())
        {
            int cur = q.Remove();
            if (prev + cur == target) return true;
            prev = cur;
        }
        return false;
    }
    public static bool HasAdjacentSumKeep(Queue<int> q, int target)
    {
        Queue<int> copy = new Queue<int>();
        bool found = false;
        bool first = true; int prev = 0;
        while (!q.IsEmpty())
        {
            int cur = q.Remove();
            if (!first && prev + cur == target) found = true;
            first = false; prev = cur;
            copy.Insert(cur);
        }
        while (!copy.IsEmpty()) q.Insert(copy.Remove());
        return found;
    }
    // D09
    public static Queue<int> TakeGroup(Queue<int> q, int k)
    {
        Queue<int> g = new Queue<int>();
        for (int i = 0; i < k && !q.IsEmpty(); i++) g.Insert(q.Remove());
        return g;
    }
    public static Queue<Queue<int>> Split(Queue<int> q, int k)
    {
        Queue<Queue<int>> r = new Queue<Queue<int>>();
        while (!q.IsEmpty()) r.Insert(TakeGroup(q, k));
        return r;
    }
    // D10
    public static Node<int> RemoveAdjacentDuplicates(Node<int> first)
    {
        Node<int> p = first;
        while (p != null && p.HasNext())
        {
            if (p.GetValue() == p.GetNext().GetValue()) p.SetNext(p.GetNext().GetNext());
            else p = p.GetNext();
        }
        return first;
    }
    // D11
    public static Node<Run> Summarize(Node<int> first)
    {
        Node<Run> head = null, tail = null;
        Node<int> p = first;
        while (p != null)
        {
            int v = p.GetValue(), len = 0;
            while (p != null && p.GetValue() == v) { len++; p = p.GetNext(); }
            Node<Run> n = new Node<Run>(new Run(v, len));
            if (head == null) head = n; else tail.SetNext(n);
            tail = n;
        }
        return head;
    }
    // D12
    public static bool Contains(Node<int> lst, int x)
    {
        while (lst != null) { if (lst.GetValue() == x) return true; lst = lst.GetNext(); }
        return false;
    }
    public static Node<int> Intersection(Node<int> l1, Node<int> l2)
    {
        Node<int> res = null;
        for (Node<int> p = l1; p != null; p = p.GetNext())
        {
            int v = p.GetValue();
            if (Contains(l2, v) && !Contains(res, v)) res = new Node<int>(v, res);
        }
        return res;
    }
    // D13
    public static bool AllPathsRise(BinNode<int> root)
    {
        if (root == null) return true;
        if (root.HasLeft() && root.GetLeft().GetValue() <= root.GetValue()) return false;
        if (root.HasRight() && root.GetRight().GetValue() <= root.GetValue()) return false;
        return AllPathsRise(root.GetLeft()) && AllPathsRise(root.GetRight());
    }
    // D14
    public static int LeavesSum(BinNode<int> t)
    {
        if (t == null) return 0;
        if (!t.HasLeft() && !t.HasRight()) return t.GetValue();
        return LeavesSum(t.GetLeft()) + LeavesSum(t.GetRight());
    }
    public static int CountLeavesAbove(BinNode<int> t, int x)
    {
        if (t == null) return 0;
        if (!t.HasLeft() && !t.HasRight()) return t.GetValue() > x ? 1 : 0;
        return CountLeavesAbove(t.GetLeft(), x) + CountLeavesAbove(t.GetRight(), x);
    }
    // D15
    public static int DeepestLeaf(BinNode<int> t, int x)
    {
        if (t == null) return -1;
        if (!t.HasLeft() && !t.HasRight()) return t.GetValue() == x ? 0 : -1;
        int m = Math.Max(DeepestLeaf(t.GetLeft(), x), DeepestLeaf(t.GetRight(), x));
        if (m == -1) return -1;
        return m + 1;
    }
    // D16
    public static int RemoveBottom(Stack<int> s)
    {
        int top = s.Pop();
        if (s.IsEmpty()) return top;
        int bottom = RemoveBottom(s);
        s.Push(top);
        return bottom;
    }
    public static void BottomToTop(Stack<int> s)
    {
        if (s.IsEmpty()) return;
        int b = RemoveBottom(s);
        s.Push(b);
    }
    public static void RotateK(Stack<int> s, int k)
    {
        if (k == 0) return;
        BottomToTop(s);
        RotateK(s, k - 1);
    }
    // D17
    public static Stack<int> OnePerRun(Stack<int> s)
    {
        Stack<int> tmp = new Stack<int>();
        while (!s.IsEmpty())
        {
            int v = s.Pop();
            if (tmp.IsEmpty() || tmp.Top() != v) tmp.Push(v);
        }
        Stack<int> res = new Stack<int>();
        while (!tmp.IsEmpty()) res.Push(tmp.Pop());
        return res;
    }
    public static void RemoveRepeatedRuns(Stack<int> s)
    {
        Stack<int> tmp = new Stack<int>();
        while (!s.IsEmpty())
        {
            int v = s.Pop(), c = 1;
            while (!s.IsEmpty() && s.Top() == v) { s.Pop(); c++; }
            if (c == 1) tmp.Push(v);
        }
        while (!tmp.IsEmpty()) s.Push(tmp.Pop());
    }
    // D18
    public static bool MatchFrom(BinNode<char> n, string s, int i)
    {
        if (n == null || n.GetValue() != s[i]) return false;
        if (i == s.Length - 1) return !n.HasLeft() && !n.HasRight();
        return MatchFrom(n.GetLeft(), s, i + 1) || MatchFrom(n.GetRight(), s, i + 1);
    }
    public static bool ExistsPath(BinNode<char> root, string s)
    {
        if (root == null) return false;
        return MatchFrom(root, s, 0) || ExistsPath(root.GetLeft(), s) || ExistsPath(root.GetRight(), s);
    }
    // D19
    public static int TotalSeats(Queue<Booking> q, int flight)
    {
        int sum = 0;
        q.Insert(null);
        Booking b = q.Remove();
        while (b != null)
        {
            if (b.GetFlight() == flight) sum += b.GetSeats();
            q.Insert(b);
            b = q.Remove();
        }
        return sum;
    }
    public static int Size(Queue<Booking> q)
    {
        int n = 0;
        q.Insert(null);
        Booking b = q.Remove();
        while (b != null) { n++; q.Insert(b); b = q.Remove(); }
        return n;
    }
    public static bool Has(Queue<int> r, int f)
    {
        Queue<int> tmp = new Queue<int>();
        bool found = false;
        while (!r.IsEmpty()) { int v = r.Remove(); if (v == f) found = true; tmp.Insert(v); }
        while (!tmp.IsEmpty()) r.Insert(tmp.Remove());
        return found;
    }
    public static Queue<int> TopFlights(Queue<Booking> q)
    {
        Queue<int> res = new Queue<int>();
        int n = Size(q), max = 0;
        for (int i = 0; i < n; i++)
        {
            Booking b = q.Remove(); q.Insert(b);
            max = Math.Max(max, TotalSeats(q, b.GetFlight()));
        }
        for (int i = 0; i < n; i++)
        {
            Booking b = q.Remove(); q.Insert(b);
            int f = b.GetFlight();
            if (TotalSeats(q, f) == max && !Has(res, f)) res.Insert(f);
        }
        return res;
    }
    // D20
    public static bool IsPeak(Queue<int> q, int pos)
    {
        Queue<int> tmp = new Queue<int>();
        int i = 0, a = 0, b = 0, c = 0;
        bool hasA = false, hasC = false;
        while (!q.IsEmpty())
        {
            int v = q.Remove();
            tmp.Insert(v);
            i++;
            if (i == pos - 1) { a = v; hasA = true; }
            if (i == pos) b = v;
            if (i == pos + 1) { c = v; hasC = true; }
        }
        while (!tmp.IsEmpty()) q.Insert(tmp.Remove());
        return hasA && hasC && b > a && b > c;
    }
    public static int CountPeaks(Queue<int> q)
    {
        Queue<int> tmp = new Queue<int>();
        int count = 0, i = 0, a = 0, b = 0;
        while (!q.IsEmpty())
        {
            int v = q.Remove();
            tmp.Insert(v);
            i++;
            if (i >= 3 && b > a && b > v) count++;
            a = b; b = v;
        }
        while (!tmp.IsEmpty()) q.Insert(tmp.Remove());
        return count;
    }

    static Stack<int> S(params int[] topFirst) { Stack<int> s = new Stack<int>(); for (int i = topFirst.Length - 1; i >= 0; i--) s.Push(topFirst[i]); return s; }
    static Queue<int> Q(params int[] h) { Queue<int> q = new Queue<int>(); foreach (int x in h) q.Insert(x); return q; }
    static Node<int> L(params int[] v) { Node<int> h = null; for (int i = v.Length - 1; i >= 0; i--) h = new Node<int>(v[i], h); return h; }
    static string QQ(Queue<Queue<int>> qq) { string r = ""; while (!qq.IsEmpty()) r += qq.Remove().ToString(); return r; }
    static void Pr(string n, object v) { Console.WriteLine(n + " = " + v); }

    static void Main()
    {
        int[] a = { 6, 3, 0, 5 };
        Pr("D01 CountEven", CountEven(a, 0)); Pr("D01 sub", CountEven(a,1)+","+CountEven(a,2)+","+CountEven(a,3)+","+CountEven(a,4));
        Pr("D01 SumEven", SumEven(a, 0)); Pr("D01 SumEven(a,2)", SumEven(a, 2)); Pr("D01 empty", CountEven(new int[0],0));
        Pr("D02 5231", CountFalls(5231)); Pr("D02 7", CountFalls(7)); Pr("D02 9651", CountFalls(9651)); Pr("D02 1234", CountFalls(1234));
        Pr("D02 AllDiff 5231", AllDifferent(5231)); Pr("D02 AllDiff 5221", AllDifferent(5221)); Pr("D02 AllDiff 4", AllDifferent(4)); Pr("D02 AllDiff 121",AllDifferent(121)); Pr("D02 AllDiff 1001", AllDifferent(1001));
        int[] b = { 5, 2, 8, 1 };
        Pr("D03 0", AltSum(b, 0)); Pr("D03 1", AltSum(b, 1)); Pr("D03 2", AltSum(b, 2)); Pr("D03 3", AltSum(b, 3)); Pr("D03 4", AltSum(b, 4));
        Stack<int> s = S(7, 7, 4, 7); Pr("D04 ret", RemoveTopRun(s)); Pr("D04 after", s);
        s = S(5, 5, 5); Pr("D04 all", RemoveTopRun(s) + " " + s.IsEmpty()); Pr("D04 empty", RemoveTopRun(new Stack<int>()));
        s = S(3, 4, 5, 1); Stack<int> r = PairSums(s); Pr("D05 res", r); Pr("D05 orig", s);
        Pr("D05 empty", PairSums(new Stack<int>()));
        Stack<int> x1 = S(1, 2, 3), x2 = S(1, 2, 3), x3 = S(1, 9, 3), x4 = S(1, 2);
        Pr("D06 eq", SameStacks(x1, x2) + " " + x1 + x2); Pr("D06 neq", SameStacks(x1, x3)); Pr("D06 len", SameStacks(x1, x4) + " " + x1 + x4);
        Pr("D06 diff eq", CountDiff(x1, x2)); Pr("D06 diff", CountDiff(x1, x3)); Pr("D06 difflen", CountDiff(x1, x4) + " " + x1 + x4); Pr("D06 e e", SameStacks(new Stack<int>(), new Stack<int>()) + " " + CountDiff(new Stack<int>(), new Stack<int>()));
        Queue<int> q = Q(4, 7, 3, 3, 1); Pr("D07", CountDrops(q) + " " + q); Pr("D07 empty", CountDrops(Q())); Pr("D07 one", CountDrops(Q(5)));
        Pr("D07 ok2", CountDrops(Q(9, 8, 7)));
        Pr("D08 [5] t10", HasAdjacentSum(Q(5), 10)); Pr("D08 [3,3] t6", HasAdjacentSum(Q(3, 3), 6)); Pr("D08 [3] t6", HasAdjacentSum(Q(3), 6));
        Pr("D08 [2,5,-1,4] 4", HasAdjacentSum(Q(2, 5, -1, 4), 4)); Pr("D08 [2,5,-1,4] 7", HasAdjacentSum(Q(2, 5, -1, 4), 7));Pr("D08 [2,5,-1,4] 6", HasAdjacentSum(Q(2, 5, -1, 4), 6));
        q = Q(2, 5, -1, 4); Pr("D08 keep", HasAdjacentSumKeep(q, 4) + " " + q); q = Q(); Pr("D08 keep empty", HasAdjacentSumKeep(q, 0));
        q = Q(3, 5, 8, 9, 12); Pr("D09 split", QQ(Split(q, 2))); Pr("D09 empty", Split(Q(), 3).IsEmpty()); Pr("D09 short", QQ(Split(Q(1, 2), 5)));
        Pr("D09 take", TakeGroup(Q(1,2), 5));
        Pr("D10", RemoveAdjacentDuplicates(L(5, 5, 2, 5, 5, 8))); Pr("D10 null", RemoveAdjacentDuplicates(null) == null); Pr("D10 all", RemoveAdjacentDuplicates(L(4, 4, 4)));
        Node<Run> sm = Summarize(L(4, 4, 4, 7, 4, 4)); string o = ""; while (sm != null) { o += "(" + sm.GetValue().GetValue() + "," + sm.GetValue().GetLength() + ")"; sm = sm.GetNext(); } Pr("D11", o); Pr("D11 null", Summarize(null) == null);
        Pr("D12", Intersection(L(3, 1, 3, 5, 2), L(2, 3, 9, 3))); Pr("D12 none", Intersection(L(1, 2), L(3)) == null); Pr("D12 null", Intersection(null, L(3)) == null);
        BinNode<int> t1 = new BinNode<int>(new BinNode<int>(new BinNode<int>(4), 5, null), 3, new BinNode<int>(8));
        Pr("D13 bad", AllPathsRise(t1));
        BinNode<int> t2 = new BinNode<int>(new BinNode<int>(new BinNode<int>(7), 5, new BinNode<int>(6)), 3, new BinNode<int>(8));
        Pr("D13 good", AllPathsRise(t2)); Pr("D13 null", AllPathsRise(null)); Pr("D13 single", AllPathsRise(new BinNode<int>(1)));
        // tree 5(2(-,7), -3)
        BinNode<int> t3 = new BinNode<int>(new BinNode<int>(null, 2, new BinNode<int>(7)), 5, new BinNode<int>(-3));
        Pr("D14 sum", LeavesSum(t3)); Pr("D14 cnt>0", CountLeavesAbove(t3, 0)); Pr("D14 cnt>-5", CountLeavesAbove(t3, -5)); Pr("D14 cnt>7", CountLeavesAbove(t3, 7)); Pr("D14 null", LeavesSum(null));
        // D15 tree: 4( 4(2,4), 1(-,3(-,4)) )
        BinNode<int> t4 = new BinNode<int>(
            new BinNode<int>(new BinNode<int>(2), 4, new BinNode<int>(4)), 4,
            new BinNode<int>(null, 1, new BinNode<int>(null, 3, new BinNode<int>(4))));
        Pr("D15 x=4", DeepestLeaf(t4, 4)); Pr("D15 x=2", DeepestLeaf(t4, 2)); Pr("D15 x=1", DeepestLeaf(t4, 1)); Pr("D15 x=9", DeepestLeaf(t4, 9)); Pr("D15 null", DeepestLeaf(null, 4)); Pr("D15 single", DeepestLeaf(new BinNode<int>(4), 4));
        s = S(1, 2, 3, 4); Pr("D16 bottom", RemoveBottom(s) + " " + s); s = S(1, 2, 3, 4); BottomToTop(s); Pr("D16 b2t", s); BottomToTop(s); Pr("D16 b2t2", s);
        s = new Stack<int>(); BottomToTop(s); Pr("D16 empty", s); s = S(1, 2, 3, 4); RotateK(s, 3); Pr("D16 k3", s); s = S(1, 2, 3, 4); RotateK(s, 4); Pr("D16 k4", s); s = S(9); BottomToTop(s); Pr("D16 one", s);
        s = S(3, 3, 8, 2, 2, 2); Pr("D17 one", OnePerRun(S(3, 3, 8, 2, 2, 2))); RemoveRepeatedRuns(s); Pr("D17 rm", s);
        Pr("D17 one2", OnePerRun(S(5,1,1,5))); s = S(5,1,1,5); RemoveRepeatedRuns(s); Pr("D17 rm2", s);
        BinNode<char> ct = new BinNode<char>(new BinNode<char>(new BinNode<char>('c'), 'b', new BinNode<char>('d')), 'a', new BinNode<char>(null, 'c', new BinNode<char>('d')));
        foreach (string w in new[] { "abd", "ab", "acd", "ac", "bc", "bd", "cd", "abc", "a", "d", "abdd" }) Pr("D18 Match(" + w + ")", MatchFrom(ct, w, 0) + " Exists=" + ExistsPath(ct, w));
        Pr("D18 null", ExistsPath(null, "a"));
        Queue<Booking> bq = new Queue<Booking>();
        bq.Insert(new Booking(101, 3)); bq.Insert(new Booking(205, 4)); bq.Insert(new Booking(101, 2)); bq.Insert(new Booking(330, 1)); bq.Insert(new Booking(205, 1));
        Pr("D19 total 101", TotalSeats(bq, 101)); Pr("D19 total 205", TotalSeats(bq, 205)); Pr("D19 total 999", TotalSeats(bq, 999)); Pr("D19 size", Size(bq));
        Pr("D19 top", TopFlights(bq)); Pr("D19 size after", Size(bq));
        bq.Insert(new Booking(330, 4)); Pr("D19 top2", TopFlights(bq)); Pr("D19 empty", TopFlights(new Queue<Booking>()));
        Pr("D19 tot empty", TotalSeats(new Queue<Booking>(), 1));
        q = Q(2, 9, 4, 4, 7, 1, 5); for (int i = 1; i <= 7; i++) Pr("D20 IsPeak " + i, IsPeak(q, i)); Pr("D20 q", q); Pr("D20 count", CountPeaks(q) + " " + q);
        Pr("D20 len2", CountPeaks(Q(5, 1))); Pr("D20 len3", CountPeaks(Q(1, 5, 1))); Pr("D20 empty", CountPeaks(Q())); Pr("D20 eq", CountPeaks(Q(1, 5, 5, 1)));
    }
}
