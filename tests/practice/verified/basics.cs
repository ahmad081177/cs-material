using System;
using System.Collections.Generic;

public static class Q01 {
//#snip B01
    public static int What(int[] a)
    {
        int current = 0, best = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] > 0)
                current++;
            else
                current = 0;
            if (current > best)
                best = current;
        }
        return best;
    }
//#end
    public static int WhatZero(int[] a)
    {
        int current = 0, best = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] >= 0)
                current++;
            else
                current = 0;
            if (current > best)
                best = current;
        }
        return best;
    }
}

public static class Q03 {
//#snip B03a
    public static bool Alternate(int n)
    {
        while (n >= 10)
        {
            int last = n % 10;
            int prev = (n / 10) % 10;
            if (last % 2 == prev % 2)
                return false;
            n = n / 10;
        }
        return true;
    }
//#end
//#snip B03b
    public static void PrintAlternate(int low, int high)
    {
        for (int n = low; n <= high; n++)
        {
            if (Alternate(n))
                Console.WriteLine(n);
        }
    }
//#end
}

public static class Q04 {
//#snip B04a
    public static int ProperSum(int n)
    {
        int sum = 0;
        for (int d = 1; d <= n / 2; d++)
        {
            if (n % d == 0)
                sum += d;
        }
        return sum;
    }
//#end
//#snip B04b
    public static bool IsAbundant(int n)
    {
        return ProperSum(n) > n;
    }
//#end
//#snip B04c
    public static void PrintAbundant(int from, int to)
    {
        for (int n = from; n <= to; n++)
        {
            if (IsAbundant(n))
                Console.WriteLine(n);
        }
    }
//#end
}

public static class Q05 {
//#snip B05a
    public static int Category(int value, int low, int high)
    {
        if (value < low)
            return -1;
        if (value > high)
            return 1;
        return 0;
    }
//#end
//#snip B05b
    public static int[] Classify(int[] readings, int low, int high)
    {
        int[] result = new int[readings.Length];
        for (int i = 0; i < readings.Length; i++)
            result[i] = Category(readings[i], low, high);
        return result;
    }
//#end
//#snip B05c
    public static int CountInRange(int[] categories)
    {
        int count = 0;
        for (int i = 0; i < categories.Length; i++)
        {
            if (categories[i] == 0)
                count++;
        }
        return count;
    }
//#end
}

public static class Q06 {
//#snip B06a
    public static int[] MultiplesFirst(int[] a)
    {
        int[] result = new int[a.Length];
        int k = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] % 3 == 0)
            {
                result[k] = a[i];
                k++;
            }
        }
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] % 3 != 0)
            {
                result[k] = a[i];
                k++;
            }
        }
        return result;
    }
//#end
//#snip B06b
    public static void MultiplesFirstInPlace(int[] a)
    {
        int[] temp = new int[a.Length];
        int k = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] % 3 == 0)
            {
                temp[k] = a[i];
                k++;
            }
        }
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] % 3 != 0)
            {
                temp[k] = a[i];
                k++;
            }
        }
        for (int i = 0; i < a.Length; i++)
            a[i] = temp[i];
    }
//#end
}

public static class Q07 {
//#snip B07a
    public static int CountRises(int[] heights, int step)
    {
        int count = 0;
        for (int i = 0; i < heights.Length - 1; i++)
        {
            if (heights[i + 1] - heights[i] >= step)
                count++;
        }
        return count;
    }
//#end
//#snip B07b
    public static int LongestChainStart(int[] heights, int step)
    {
        int bestStart = -1, bestLen = 0;
        int curLen = 0;
        for (int i = 0; i < heights.Length - 1; i++)
        {
            if (heights[i + 1] - heights[i] >= step)
            {
                curLen++;
                if (curLen > bestLen)
                {
                    bestLen = curLen;
                    bestStart = i - curLen + 1;
                }
            }
            else
                curLen = 0;
        }
        return bestStart;
    }
//#end
}

public static class Q08 {
//#snip B08a
    public static int CountLetter(string code, char ch)
    {
        int count = 0;
        for (int i = 0; i < code.Length; i++)
        {
            if (code[i] == ch)
                count++;
        }
        return count;
    }
//#end
//#snip B08b
    public static bool SameLetters(string a, string b)
    {
        for (char ch = 'A'; ch <= 'Z'; ch++)
        {
            if (CountLetter(a, ch) != CountLetter(b, ch))
                return false;
        }
        return true;
    }
//#end
//#snip B08c
    public static void PrintSamePairs(string[] codes)
    {
        for (int i = 0; i < codes.Length - 1; i++)
        {
            for (int j = i + 1; j < codes.Length; j++)
            {
                if (SameLetters(codes[i], codes[j]))
                    Console.WriteLine(i + " " + j);
            }
        }
    }
//#end
}

public static class Q09 {
//#snip B09a
    public static int[] TeamSums(int[] team, int[] grade)
    {
        int[] sums = new int[10];
        for (int i = 0; i < team.Length; i++)
            sums[team[i]] += grade[i];
        return sums;
    }
//#end
//#snip B09b
    public static int BestTeam(int[] team, int[] grade)
    {
        int[] sums = TeamSums(team, grade);
        int best = 0;
        for (int t = 1; t < 10; t++)
        {
            if (sums[t] > sums[best])
                best = t;
        }
        return best;
    }
//#end
//#snip B09c
    public static int BestAverageTeam(int[] team, int[] grade)
    {
        int[] sums = new int[10];
        int[] counts = new int[10];
        for (int i = 0; i < team.Length; i++)
        {
            sums[team[i]] += grade[i];
            counts[team[i]]++;
        }
        int best = -1;
        double bestAvg = 0;
        for (int t = 0; t < 10; t++)
        {
            if (counts[t] > 0)
            {
                double avg = (double)sums[t] / counts[t];
                if (best == -1 || avg > bestAvg)
                {
                    best = t;
                    bestAvg = avg;
                }
            }
        }
        return best;
    }
//#end
}

//#snip B10a
public class Loan
{
    private int branch;
    private int days;
    private bool returned;

    public Loan(int branch, int days)
    {
        this.branch = branch;
        this.days = days;
        this.returned = false;
    }
    public int GetBranch() { return branch; }
    public int GetDays() { return days; }
    public bool GetReturned() { return returned; }
    public void SetReturned(bool returned) { this.returned = returned; }

    public bool IsLate(int limit)
    {
        return !returned && days > limit;
    }
}
//#end
public static class Q10 {
//#snip B10b
    public static int[] LateByBranch(Loan[] loans, int limit)
    {
        int[] result = new int[10];
        for (int i = 0; i < loans.Length; i++)
        {
            if (loans[i].IsLate(limit))
                result[loans[i].GetBranch()]++;
        }
        return result;
    }
//#end
}

//#snip B11a
public class Student
{
    private string name;
    private int[] activities;

    public Student(string name, int[] activities)
    {
        this.name = name;
        this.activities = activities;
    }
    public string GetName() { return name; }
    public int[] GetActivities() { return activities; }

    public int SharedCount(Student other)
    {
        int[] mine = this.activities;
        int[] theirs = other.GetActivities();
        int count = 0;
        for (int i = 0; i < mine.Length; i++)
        {
            for (int j = 0; j < theirs.Length; j++)
            {
                if (mine[i] == theirs[j])
                    count++;
            }
        }
        return count;
    }
}
//#end
public static class Q11 {
//#snip B11b
    public static int CountPairs(Student[] students, int k)
    {
        int pairs = 0;
        for (int i = 0; i < students.Length - 1; i++)
        {
            for (int j = i + 1; j < students.Length; j++)
            {
                if (students[i].SharedCount(students[j]) >= k)
                    pairs++;
            }
        }
        return pairs;
    }
//#end
}

//#snip B12a
public class Lesson
{
    private int hour;
    private int minute;
    private int duration;
    private int topic;

    public Lesson(int hour, int minute, int duration, int topic)
    {
        this.hour = hour;
        this.minute = minute;
        this.duration = duration;
        this.topic = topic;
    }
    public int GetHour() { return hour; }
    public int GetMinute() { return minute; }
    public int GetDuration() { return duration; }
    public int GetTopic() { return topic; }

    public bool StartsBefore(Lesson other)
    {
        int mine = hour * 60 + minute;
        int theirs = other.GetHour() * 60 + other.GetMinute();
        return mine < theirs;
    }
}
//#end
public static class Q12 {
//#snip B12b
    public static int EarliestIndex(Lesson[] lessons)
    {
        int best = 0;
        for (int i = 1; i < lessons.Length; i++)
        {
            if (lessons[i].StartsBefore(lessons[best]))
                best = i;
        }
        return best;
    }
//#end
//#snip B12c
    public static int[] MinutesByTopic(Lesson[] lessons)
    {
        int[] minutes = new int[10];
        for (int i = 0; i < lessons.Length; i++)
            minutes[lessons[i].GetTopic()] += lessons[i].GetDuration();
        return minutes;
    }
//#end
}

public static class Q13 {
//#snip B13a
    public static int HallTotal(int[,] visitors, int hall)
    {
        int sum = 0;
        for (int day = 0; day < visitors.GetLength(0); day++)
            sum += visitors[day, hall];
        return sum;
    }
//#end
//#snip B13b
    public static int BusiestDay(int[,] visitors)
    {
        int bestDay = 0, bestSum = -1;
        for (int day = 0; day < visitors.GetLength(0); day++)
        {
            int sum = 0;
            for (int hall = 0; hall < visitors.GetLength(1); hall++)
                sum += visitors[day, hall];
            if (sum > bestSum)
            {
                bestSum = sum;
                bestDay = day;
            }
        }
        return bestDay;
    }
//#end
//#snip B13c
    public static int CountAlwaysVisited(int[,] visitors)
    {
        int count = 0;
        for (int hall = 0; hall < visitors.GetLength(1); hall++)
        {
            bool always = true;
            for (int day = 0; day < visitors.GetLength(0); day++)
            {
                if (visitors[day, hall] == 0)
                    always = false;
            }
            if (always)
                count++;
        }
        return count;
    }
//#end
}

//#snip B14a
public class Date
{
    private int day;
    private int month;
    private int year;

    public Date(int day, int month, int year)
    {
        this.day = day;
        this.month = month;
        this.year = year;
    }
    public int GetDay() { return day; }
    public int GetMonth() { return month; }
    public int GetYear() { return year; }

    public bool IsBefore(Date other)
    {
        if (year != other.GetYear())
            return year < other.GetYear();
        if (month != other.GetMonth())
            return month < other.GetMonth();
        return day < other.GetDay();
    }
}
public class Meeting
{
    private string hall;
    private Date date;

    public Meeting(string hall, Date date)
    {
        this.hall = hall;
        this.date = date;
    }
    public string GetHall() { return hall; }
    public Date GetDate() { return date; }
}
//#end
public static class Q14 {
//#snip B14b
    public static Meeting Earliest(Meeting[] meetings)
    {
        Meeting best = meetings[0];
        for (int i = 1; i < meetings.Length; i++)
        {
            if (meetings[i].GetDate().IsBefore(best.GetDate()))
                best = meetings[i];
        }
        return best;
    }
//#end
//#snip B14c
    public static int CountInMonth(Meeting[] meetings, int month, int year)
    {
        int count = 0;
        for (int i = 0; i < meetings.Length; i++)
        {
            Date d = meetings[i].GetDate();
            if (d.GetMonth() == month && d.GetYear() == year)
                count++;
        }
        return count;
    }
//#end
}

public static class Q15 {
//#snip B15a
    public static bool IsPalindrome(string s)
    {
        for (int i = 0; i < s.Length / 2; i++)
        {
            if (s[i] != s[s.Length - 1 - i])
                return false;
        }
        return true;
    }
//#end
//#snip B15b
    public static bool IsSpecial(string s)
    {
        if (!IsPalindrome(s))
            return false;
        int distinct = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (s.IndexOf(s[i]) == i)
                distinct++;
        }
        return distinct == 3;
    }
//#end
//#snip B15c
    public static int CountSpecial(string[] words)
    {
        int count = 0;
        for (int i = 0; i < words.Length; i++)
        {
            if (IsSpecial(words[i]))
                count++;
        }
        return count;
    }
//#end
}

public static class Q16 {
//#snip B16a
    public static int[] Differences(int[] a, int[] b)
    {
        int n = Math.Min(a.Length, b.Length);
        int[] diff = new int[n];
        for (int i = 0; i < n; i++)
            diff[i] = Math.Abs(a[i] - b[i]);
        return diff;
    }
//#end
//#snip B16b
    public static int CountAbove(int[] a, int[] b, int limit)
    {
        int[] diff = Differences(a, b);
        int count = 0;
        for (int i = 0; i < diff.Length; i++)
        {
            if (diff[i] > limit)
                count++;
        }
        return count;
    }
//#end
//#snip B16c
    public static int[] Unmatched(int[] a, int[] b)
    {
        int[] longer = a, shorter = b;
        if (b.Length > a.Length)
        {
            longer = b;
            shorter = a;
        }
        int[] rest = new int[longer.Length - shorter.Length];
        for (int i = 0; i < rest.Length; i++)
            rest[i] = longer[shorter.Length + i];
        return rest;
    }
//#end
}

public static class Q17 {
//#snip B17a
    public static bool IsBalanceCenter(int[] a, int i)
    {
        int before = 0, after = 0;
        for (int k = 0; k < i; k++)
            before += a[k];
        for (int k = i + 1; k < a.Length; k++)
            after += a[k];
        return before == after;
    }
//#end
//#snip B17b
    public static int[] AllCenters(int[] a)
    {
        int count = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (IsBalanceCenter(a, i))
                count++;
        }
        int[] result = new int[count];
        int k = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (IsBalanceCenter(a, i))
            {
                result[k] = i;
                k++;
            }
        }
        return result;
    }
//#end
}

public static class Q18 {
//#snip B18a
    public static int PiecesDone(int[] times, int seconds)
    {
        int total = 0;
        for (int i = 0; i < times.Length; i++)
            total += (seconds + 2) / (times[i] + 2);
        return total;
    }
//#end
//#snip B18b
    public static int MinSeconds(int[] times, int target)
    {
        int seconds = 0;
        while (PiecesDone(times, seconds) < target)
            seconds++;
        return seconds;
    }
//#end
    // brute-force simulation for cross-check
    public static int Sim(int t, int s)
    {
        int done = 0; int time = 0;
        while (true) { time += t; if (time > s) break; done++; time += 2; }
        return done;
    }
}

//#snip B19a
public class Member
{
    private string name;
    private int visits;

    public Member(string name)
    {
        this.name = name;
        this.visits = 0;
    }
    public string GetName() { return name; }
    public int GetVisits() { return visits; }
    public void SetName(string name) { this.name = name; }
    public void SetVisits(int visits) { this.visits = visits; }

    public void AddVisit()
    {
        visits++;
    }
    public int VisitsDiff(Member other)
    {
        return visits - other.GetVisits();
    }
}
//#end
public static class Q19 {
//#snip B19b
    public static string[] NamesAbove(Member[] members, int limit)
    {
        int count = 0;
        for (int i = 0; i < members.Length; i++)
        {
            if (members[i].GetVisits() > limit)
                count++;
        }
        string[] names = new string[count];
        int k = 0;
        for (int i = 0; i < members.Length; i++)
        {
            if (members[i].GetVisits() > limit)
            {
                names[k] = members[i].GetName();
                k++;
            }
        }
        return names;
    }
//#end
}

//#snip B20a
public class Pixel
{
    private int r;
    private int g;
    private int b;

    public Pixel(int r, int g, int b)
    {
        this.r = r;
        this.g = g;
        this.b = b;
    }
    public int GetR() { return r; }
    public int GetG() { return g; }
    public int GetB() { return b; }

    public bool IsGray()
    {
        return r == g && g == b;
    }
}
//#end
public static class Q20 {
//#snip B20b
    public static int CountGray(Pixel[] pixels)
    {
        int count = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].IsGray())
                count++;
        }
        return count;
    }
//#end
//#snip B20c
    public static bool MostlyGray(Pixel[] pixels)
    {
        return CountGray(pixels) * 2 > pixels.Length;
    }
//#end
}

public static class P {
    static string J(int[] a) { return "{" + string.Join(",", a) + "}"; }
    static void Main()
    {
        Console.WriteLine("B01 " + Q01.What(new int[] {2,-1,3,5,0,7}) + " " + Q01.What(new int[]{1,2,3,4,-1}) + " " + Q01.What(new int[0]) + " " + Q01.WhatZero(new int[]{2,-1,3,5,0,7}));
        // B02
        {
            int n = 53042; int count = 0, sum = 0;
            while (n > 0) { int d = n % 10; if (d > 2) { sum += d; count++; } n /= 10; }
            Console.WriteLine("B02 " + count + " " + sum);
            foreach (int m in new int[]{4521,1360,3600,1450, 1111}) {
                int x=m,c=0,s=0; while(x>0){int d=x%10; if(d>2){s+=d;c++;} x/=10;} Console.WriteLine("  "+m+" -> "+c+" "+s);
            }
        }
        Console.WriteLine("B03 " + Q03.Alternate(2701)+" "+Q03.Alternate(1010)+" "+Q03.Alternate(4468)+" "+Q03.Alternate(10)+" "+Q03.Alternate(1330)+" "+Q03.Alternate(98));
        Console.WriteLine("B03 print 10..40:"); Q03.PrintAlternate(10, 40);
        Console.WriteLine("B04 ProperSum(12)=" + Q04.ProperSum(12)+" (1)="+Q04.ProperSum(1)+" (6)="+Q04.ProperSum(6)+" (8)="+Q04.ProperSum(8)+" (2)="+Q04.ProperSum(2)+" (3)="+Q04.ProperSum(3)+" (28)="+Q04.ProperSum(28));
        Console.WriteLine("B04 print 10..30:"); Q04.PrintAbundant(10, 30);
        {
            int[] r = {9,10,20,21,15}; int[] c = Q05.Classify(r, 10, 20);
            Console.WriteLine("B05 " + J(c) + " " + Q05.CountInRange(c) + " " + Q05.CountInRange(new int[0]) + " orig " + J(r));
        }
        {
            int[] a = {5,3,8,6,0,7,-3,-2}; int[] b = Q06.MultiplesFirst(a); Console.WriteLine("B06 " + J(b) + " orig " + J(a));
            Q06.MultiplesFirstInPlace(a); Console.WriteLine("B06 inplace " + J(a)+ " empty " + J(Q06.MultiplesFirst(new int[0])) + " none " + J(Q06.MultiplesFirst(new int[]{1,2,4})));
            Console.WriteLine(J(Q06.MultiplesFirst(new int[]{5,3,8,6,0,7})));
        }
        {
            int[] h = {3,5,9,12,4,6,10,10,15};
            Console.WriteLine("B07 " + Q07.CountRises(h,2)+" "+Q07.LongestChainStart(h,2)+" step5:"+Q07.CountRises(h,5)+" "+Q07.LongestChainStart(h,5)+" single:"+Q07.CountRises(new int[]{4},1)+" "+Q07.LongestChainStart(new int[]{4},1));
            Console.WriteLine("B07 tie: " + Q07.LongestChainStart(new int[]{1,3,5,0,2,4},2) + " late " + Q07.LongestChainStart(new int[]{1,1,2,4,6,9},2));
        }
        {
            Console.WriteLine("B08 " + Q08.CountLetter("BANANA",'A') + " " + Q08.SameLetters("ABC","CAB")+" "+Q08.SameLetters("AAB","ABB")+" "+Q08.SameLetters("AB","ABB"));
            Q08.PrintSamePairs(new string[]{"ABC","CAB","AAB","BCA","BAA"});
        }
        {
            int[] team={2,5,2,7,5,2}; int[] grade={80,90,60,100,70,70};
            Console.WriteLine("B09 " + J(Q09.TeamSums(team,grade)) + " best " + Q09.BestTeam(team,grade) + " avg " + Q09.BestAverageTeam(team,grade) + " empty " + Q09.BestTeam(new int[0],new int[0]) + " " + Q09.BestAverageTeam(new int[0],new int[0]));
        }
        {
            Loan[] l = { new Loan(2,8), new Loan(2,7), new Loan(9,12), new Loan(2,10) }; l[2].SetReturned(true);
            Console.WriteLine("B10 " + J(Q10.LateByBranch(l,7)) + " empty " + J(Q10.LateByBranch(new Loan[0],7)));
        }
        {
            Student[] s = { new Student("A", new int[]{1,2}), new Student("B", new int[]{2,3}), new Student("C", new int[]{2}), new Student("D", new int[]{}) };
            Console.WriteLine("B11 " + s[0].SharedCount(s[1]) + " " + s[0].SharedCount(s[3]) + " k1:" + Q11.CountPairs(s,1)+" k2:"+Q11.CountPairs(s,2));
            Student[] t = { new Student("A", new int[]{1,2,3}), new Student("B", new int[]{3,2,5}), new Student("C", new int[]{2,3,9}), new Student("D", new int[]{7}) };
            Console.WriteLine("B11 b " + Q11.CountPairs(t,2) + " " + Q11.CountPairs(t,1) + " " + Q11.CountPairs(t,3));
        }
        {
            Lesson[] ls = { new Lesson(9,30,45,3), new Lesson(8,15,60,3), new Lesson(8,15,30,7), new Lesson(13,0,90,0) };
            Console.WriteLine("B12 " + ls[0].StartsBefore(ls[1])+" "+ls[1].StartsBefore(ls[2])+" idx " + Q12.EarliestIndex(ls) + " " + J(Q12.MinutesByTopic(ls)));
        }
        {
            int[,] v = { {3,1,5}, {2,4,0}, {1,6,2}, {4,1,3} };
            Console.WriteLine("B13 " + Q13.HallTotal(v,1)+" "+Q13.BusiestDay(v)+" "+Q13.CountAlwaysVisited(v));
            int[,] w = { {2,0,2}, {2,1,0}, {3,4,5} };
            Console.WriteLine("B13 w " + Q13.HallTotal(w,2) + " " + Q13.BusiestDay(w) + " " + Q13.CountAlwaysVisited(w) + " tie:" + Q13.BusiestDay(new int[,]{{1,2},{2,1}}));
        }
        {
            Meeting[] m = { new Meeting("A", new Date(14,3,2026)), new Meeting("B", new Date(2,3,2026)), new Meeting("C", new Date(30,12,2025)), new Meeting("D", new Date(30,12,2025)), new Meeting("E", new Date(5,3,2026)) };
            Console.WriteLine("B14 " + Q14.Earliest(m).GetHall() + " " + Q14.CountInMonth(m,3,2026) + " " + Q14.CountInMonth(m,12,2025)+" "+Q14.CountInMonth(m,3,2025));
            Console.WriteLine("B14 " + new Date(31,12,2025).IsBefore(new Date(1,1,2026)) + " " + new Date(5,3,2026).IsBefore(new Date(5,3,2026)) + " " + new Date(6,3,2026).IsBefore(new Date(5,3,2026)));
        }
        {
            Console.WriteLine("B15 " + Q15.IsPalindrome("abcba")+" "+Q15.IsPalindrome("abba")+" "+Q15.IsPalindrome("a")+" "+Q15.IsSpecial("abcba")+" "+Q15.IsSpecial("abba")+" "+Q15.IsSpecial("abcab")+" "+Q15.IsSpecial("abcdcba")+" "+Q15.IsSpecial("aabcbaa")+" "+Q15.IsSpecial("aBcBa")+" "+Q15.IsSpecial("AbcbA"));
            Console.WriteLine("B15 count " + Q15.CountSpecial(new string[]{"abcba","abba","xyzzyx","aabcbaa","cbabc","q"}));
        }
        {
            int[] a={4,9,2,7}, b={6,1,8,3,5,10};
            Console.WriteLine("B16 " + J(Q16.Differences(a,b)) + " " + Q16.CountAbove(a,b,5) + " " + J(Q16.Unmatched(a,b)) + " " + J(Q16.Unmatched(b,a)) + " eq " + J(Q16.Unmatched(a,a)) + " " + Q16.CountAbove(a,b,8));
        }
        {
            Console.WriteLine("B17 " + J(Q17.AllCenters(new int[]{1,7,3,6,5,6})) + " " + J(Q17.AllCenters(new int[]{0,0})) + " " + J(Q17.AllCenters(new int[]{2,0,2}))+" "+J(Q17.AllCenters(new int[]{5}))+" "+J(Q17.AllCenters(new int[]{1,2}))+" "+J(Q17.AllCenters(new int[]{2,1,-1})));
        }
        {
            int[] t = {3,5};
            Console.WriteLine("B18 " + Q18.PiecesDone(t,0)+" "+Q18.PiecesDone(t,3)+" "+Q18.PiecesDone(t,5)+" "+Q18.PiecesDone(t,7)+" "+Q18.PiecesDone(t,8)+" "+Q18.PiecesDone(t,10)+" min3 "+Q18.MinSeconds(t,3)+" min1 "+Q18.MinSeconds(t,1)+" min6 "+Q18.MinSeconds(t,6));
            bool ok = true;
            for (int tt = 1; tt <= 9; tt++) for (int s = 0; s <= 80; s++) if (Q18.Sim(tt,s) != (s+2)/(tt+2)) ok = false;
            Console.WriteLine("B18 formula matches simulation: " + ok);
        }
        {
            Member[] ms = { new Member("Sara"), new Member("Omar"), new Member("Lina") };
            ms[0].AddVisit(); ms[0].AddVisit(); ms[0].AddVisit(); ms[1].AddVisit(); ms[2].AddVisit(); ms[2].AddVisit();
            Console.WriteLine("B19 " + string.Join(",", Q19.NamesAbove(ms,1)) + " diff " + ms[0].VisitsDiff(ms[1]) + " none:" + Q19.NamesAbove(ms,5).Length);
        }
        {
            Pixel[] p = { new Pixel(10,10,10), new Pixel(0,0,0), new Pixel(255,0,255), new Pixel(7,7,8) };
            Console.WriteLine("B20 " + p[0].IsGray()+" "+p[2].IsGray()+" "+Q20.CountGray(p)+" "+Q20.MostlyGray(p)+" "+Q20.MostlyGray(new Pixel[]{p[0],p[1],p[2]})+" "+Q20.MostlyGray(new Pixel[]{p[0]}));
        }
    }
}
