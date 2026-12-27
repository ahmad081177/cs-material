// Self-check for B26 (lesson site/lessons/basics/b26-string-algorithms.html + sheet site/homework/b26-homework.html).
// Run:  pwsh tools/verify/run.ps1 tools/verify/content/b26.cs
// Every Expect = one output CLAIMED by a slide or a homework solution (expected text copied from the page, not recomputed).
// Method code is copied as on the slide/sheet. Each example lives in its own namespace to avoid name clashes.
// Labels: "S<n>" = slide number in the lesson, "EX1..EX3" = exam questions (slides 19-21), "HW<nn>" = homework sheet item.
// Console.WriteLine(bool) prints "True"/"False" (as claimed on the slides).
using System;
using System.IO;

// ============================================================================
// Slide 4: loop over a string + char range checks
// ============================================================================
namespace B26_S04
{
    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S04 loop over \"Ab3!\"", () =>
            {
                string s = "Ab3!";
                for (int i = 0; i < s.Length; i++)
                {
                    char c = s[i];
                    if (c >= 'a' && c <= 'z')
                        Console.WriteLine(c + " lower");
                    else if (c >= 'A' && c <= 'Z')
                        Console.WriteLine(c + " upper");
                    else if (c >= '0' && c <= '9')
                        Console.WriteLine(c + " digit");
                    else
                        Console.WriteLine(c + " other");
                }
            }, "A upper\nb lower\n3 digit\n! other");
        }
    }
}

// ============================================================================
// Slide 5: SumDigits and c - '0'   (also slide 18 row "sum += c" claim: '7' is 55)
// ============================================================================
namespace B26_S05
{
    public static class M
    {
        public static int SumDigits(string s)
        {
            int sum = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= '0' && c <= '9')
                    sum += c - '0';
            }
            return sum;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S05 SumDigits(\"a1b2c9\")", () => Console.WriteLine(M.SumDigits("a1b2c9")), "12");
            StrCheck.T.Expect("B26 S05 '7' - '0'", () => Console.WriteLine('7' - '0'), "7");
            StrCheck.T.Expect("B26 S05/S18 (int)'7' is 55", () => Console.WriteLine((int)'7'), "55");
            StrCheck.T.Expect("B26 S05 (int)'0' is 48", () => Console.WriteLine((int)'0'), "48");
        }
    }
}

// ============================================================================
// Slide 6: CountKinds
// ============================================================================
namespace B26_S06
{
    public static class M
    {
        public static void CountKinds(string s)
        {
            int up = 0, low = 0, dig = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= 'A' && c <= 'Z') up++;
                else if (c >= 'a' && c <= 'z') low++;
                else if (c >= '0' && c <= '9') dig++;
            }
            Console.WriteLine(up + " " + low + " " + dig);
        }
    }

    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S06 CountKinds(\"Ab12c!\")", () => M.CountKinds("Ab12c!"), "1 2 2");
        }
    }
}

// ============================================================================
// Slide 7: Reverse (+ forward version res = s[i] + res)
// ============================================================================
namespace B26_S07
{
    public static class M
    {
        public static string Reverse(string s)
        {
            string res = "";
            for (int i = s.Length - 1; i >= 0; i--)
                res = res + s[i];
            return res;
        }

        public static string ReverseForward(string s)
        {
            string res = "";
            for (int i = 0; i < s.Length; i++)
                res = s[i] + res;
            return res;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S07 Reverse(\"abc\")", () => Console.WriteLine(M.Reverse("abc")), "cba");
            StrCheck.T.Expect("B26 S07 forward version res = s[i] + res on \"abc\"", () => Console.WriteLine(M.ReverseForward("abc")), "cba");
            StrCheck.T.Expect("B26 S07 Reverse(\"\") is empty", () => Console.Write(M.Reverse("")), "");
        }
    }
}

// ============================================================================
// Slide 8: OnlyLetters + char + char pitfall
// ============================================================================
namespace B26_S08
{
    public static class M
    {
        public static string OnlyLetters(string s)
        {
            string res = "";
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                    res = res + c;
            }
            return res;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S08 OnlyLetters(\"R2-D2 c3po\")", () => Console.WriteLine(M.OnlyLetters("R2-D2 c3po")), "RDcpo");
            StrCheck.T.Expect("B26 S08 'a' + 'b'", () => Console.WriteLine('a' + 'b'), "195");
            StrCheck.T.Expect("B26 S08 \"\" + 'a' + 'b'", () => Console.WriteLine("" + 'a' + 'b'), "ab");
        }
    }
}

// ============================================================================
// Slide 9: Toggle
// ============================================================================
namespace B26_S09
{
    public static class M
    {
        public static string Toggle(string s)
        {
            string res = "";
            for (int i = 0; i < s.Length; i++)
            {
                string one = s.Substring(i, 1);
                if (s[i] >= 'a' && s[i] <= 'z')
                    res = res + one.ToUpper();
                else if (s[i] >= 'A' && s[i] <= 'Z')
                    res = res + one.ToLower();
                else
                    res = res + one;
            }
            return res;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S09 Toggle(\"Hi 5!\")", () => Console.WriteLine(M.Toggle("Hi 5!")), "hI 5!");
            StrCheck.T.Expect("B26 S09 Toggle(\"Hello World\")", () => Console.WriteLine(M.Toggle("Hello World")), "hELLO wORLD");
        }
    }
}

// ============================================================================
// Slide 10: quiz 1
// ============================================================================
namespace B26_S10
{
    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S10 quiz1 r = s[i] + r, i += 2", () =>
            {
                string s = "abcdef";
                string r = "";
                for (int i = 0; i < s.Length; i += 2)
                    r = s[i] + r;
                Console.WriteLine(r);
            }, "eca");
        }
    }
}

// ============================================================================
// Slides 2, 11, 12, 13: CountSame, Common, bulls and hits
// ============================================================================
namespace B26_Bulls
{
    public static class M
    {
        public static int CountSame(string a, string b)
        {
            int count = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == b[i])
                    count++;
            }
            return count;
        }

        public static int Common(string a, string b)
        {
            int[] ca = new int[26];
            int[] cb = new int[26];
            for (int i = 0; i < a.Length; i++)
                ca[a[i] - 'a']++;
            for (int i = 0; i < b.Length; i++)
                cb[b[i] - 'a']++;
            int sum = 0;
            for (int k = 0; k < 26; k++)
                sum += Math.Min(ca[k], cb[k]);
            return sum;
        }

        public static void Game(string secret, string guess)
        {
            int bulls = CountSame(secret, guess);
            int hits = Common(secret, guess) - bulls;
            Console.WriteLine(bulls + " bulls, " + hits + " hits");
        }
    }

    public static class Check
    {
        public static void Run()
        {
            // slide 2 (hook)
            StrCheck.T.Expect("B26 S02 bulls melon/lemon", () => Console.WriteLine(M.CountSame("melon", "lemon")), "3");
            StrCheck.T.Expect("B26 S02 hits melon/lemon", () => Console.WriteLine(M.Common("melon", "lemon") - M.CountSame("melon", "lemon")), "2");
            // slide 11
            StrCheck.T.Expect("B26 S11 CountSame(\"melon\", \"lemon\")", () => Console.WriteLine(M.CountSame("melon", "lemon")), "3");
            StrCheck.T.Expect("B26 S11 CountSame(\"abc\", \"ab\") throws", () => Console.WriteLine(M.CountSame("abc", "ab")), "EXCEPTION IndexOutOfRangeException");
            // slide 12
            StrCheck.T.Expect("B26 S12 Common(\"apple\", \"plead\")", () => Console.WriteLine(M.Common("apple", "plead")), "4");
            StrCheck.T.Expect("B26 S12 Common(\"melon\", \"lemon\")", () => Console.WriteLine(M.Common("melon", "lemon")), "5");
            // slide 13
            StrCheck.T.Expect("B26 S13 melon/lemon", () => M.Game("melon", "lemon"), "3 bulls, 2 hits");
            StrCheck.T.Expect("B26 S13 apple/plead", () => M.Game("apple", "plead"), "0 bulls, 4 hits");
            StrCheck.T.Expect("B26 S13 hello/world", () => M.Game("hello", "world"), "1 bulls, 1 hits");
        }
    }
}

// ============================================================================
// Slide 14: IsPalindrome
// ============================================================================
namespace B26_S14
{
    public static class M
    {
        public static bool IsPalindrome(string s)
        {
            int i = 0, j = s.Length - 1;
            while (i < j)
            {
                if (s[i] != s[j])
                    return false;
                i++;
                j--;
            }
            return true;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S14 IsPalindrome(\"level\")", () => Console.WriteLine(M.IsPalindrome("level")), "True");
            StrCheck.T.Expect("B26 S14 IsPalindrome(\"abca\")", () => Console.WriteLine(M.IsPalindrome("abca")), "False");
            StrCheck.T.Expect("B26 S14 IsPalindrome(\"Anna\")", () => Console.WriteLine(M.IsPalindrome("Anna")), "False");
            StrCheck.T.Expect("B26 S14 IsPalindrome(\"Anna\".ToLower())", () => Console.WriteLine(M.IsPalindrome("Anna".ToLower())), "True");
        }
    }
}

// ============================================================================
// Slide 15: IsAlternating, IsIncreasing
// ============================================================================
namespace B26_S15
{
    public static class M
    {
        public static bool IsAlternating(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                bool letter = c >= 'a' && c <= 'z';
                bool digit = c >= '0' && c <= '9';
                if (i % 2 == 0 && !letter) return false;
                if (i % 2 == 1 && !digit) return false;
            }
            return true;
        }

        public static bool IsIncreasing(string s)
        {
            for (int i = 1; i < s.Length; i++)
            {
                if (s[i] <= s[i - 1])
                    return false;
            }
            return true;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S15 IsAlternating(\"a1b2c\")", () => Console.WriteLine(M.IsAlternating("a1b2c")), "True");
            StrCheck.T.Expect("B26 S15 IsAlternating(\"a1bb2\")", () => Console.WriteLine(M.IsAlternating("a1bb2")), "False");
            StrCheck.T.Expect("B26 S15 IsAlternating(\"1a\")", () => Console.WriteLine(M.IsAlternating("1a")), "False");
            StrCheck.T.Expect("B26 S15 IsIncreasing(\"adhz\")", () => Console.WriteLine(M.IsIncreasing("adhz")), "True");
            StrCheck.T.Expect("B26 S15 IsIncreasing(\"abba\")", () => Console.WriteLine(M.IsIncreasing("abba")), "False");
            StrCheck.T.Expect("B26 S15 IsIncreasing(\"\")", () => Console.WriteLine(M.IsIncreasing("")), "True");
        }
    }
}

// ============================================================================
// Slides 16-17: CountCapital, Longest, WithChar
// ============================================================================
namespace B26_S16
{
    public static class M
    {
        public static int CountCapital(string[] words)
        {
            int count = 0;
            for (int i = 0; i < words.Length; i++)
            {
                char c = words[i][0];
                if (c >= 'A' && c <= 'Z')
                    count++;
            }
            return count;
        }

        public static string Longest(string[] words)
        {
            string best = words[0];
            for (int i = 1; i < words.Length; i++)
            {
                if (words[i].Length > best.Length)
                    best = words[i];
            }
            return best;
        }

        public static string[] WithChar(string[] words, char c)
        {
            int count = 0;
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].IndexOf(c) != -1)
                    count++;
            }
            string[] res = new string[count];
            int k = 0;
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].IndexOf(c) != -1)
                {
                    res[k] = words[i];
                    k++;
                }
            }
            return res;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            string[] words = { "sun", "Moon", "sky", "Star", "galaxy" };
            StrCheck.T.Expect("B26 S16 CountCapital(words)", () => Console.WriteLine(M.CountCapital(words)), "2");
            StrCheck.T.Expect("B26 S16 Longest(words)", () => Console.WriteLine(M.Longest(words)), "galaxy");
            StrCheck.T.Expect("B26 S17 WithChar(words, 'a') printed", () =>
            {
                string[] r = M.WithChar(words, 'a');
                Console.WriteLine(r.Length);
                foreach (string w in r)
                    Console.WriteLine(w);
            }, "2\nStar\ngalaxy");
            StrCheck.T.Expect("B26 S17 WithChar(words, 'z').Length", () => Console.WriteLine(M.WithChar(words, 'z').Length), "0");
        }
    }
}

// ============================================================================
// Slide 18: common mistakes with a runtime claim
// ============================================================================
namespace B26_S18
{
    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S18 i <= s.Length prints hi then throws", () =>
            {
                string s = "hi";
                for (int i = 0; i <= s.Length; i++)
                    Console.Write(s[i]);
            }, "hiEXCEPTION IndexOutOfRangeException");
            StrCheck.T.Expect("B26 S18 unfilled string[] cell is null", () =>
            {
                string[] res = new string[3];
                res[0] = "ok";
                Console.WriteLine(res[1].Length);
            }, "EXCEPTION NullReferenceException");
        }
    }
}

// ============================================================================
// Slide 19: exam question 1, Sod
// ============================================================================
namespace B26_EX1
{
    public static class M
    {
        public static string Sod(string s)
        {
            string res = "";
            int i = 0;
            while (i < s.Length)
            {
                char c = s[i];
                int count = 0;
                while (i < s.Length && s[i] == c)
                {
                    count++;
                    i++;
                }
                res = res + c + count;
            }
            return res;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 EX1 Sod(\"aaabcc\")", () => Console.WriteLine(M.Sod("aaabcc")), "a3b1c2");
            StrCheck.T.Expect("B26 EX1 Sod(\"abc\")", () => Console.WriteLine(M.Sod("abc")), "a1b1c1");
            StrCheck.T.Expect("B26 EX1 Sod(ten a)", () => Console.WriteLine(M.Sod("aaaaaaaaaa")), "a10");
        }
    }
}

// ============================================================================
// Slide 20: exam question 2, Score
// ============================================================================
namespace B26_EX2
{
    public static class M
    {
        public static int Score(string secret, string guess)
        {
            int bulls = 0;
            int[] cs = new int[10];
            int[] cg = new int[10];
            for (int i = 0; i < secret.Length; i++)
            {
                if (secret[i] == guess[i])
                    bulls++;
                cs[secret[i] - '0']++;
                cg[guess[i] - '0']++;
            }
            int common = 0;
            for (int d = 0; d < 10; d++)
                common += Math.Min(cs[d], cg[d]);
            return bulls * 10 + (common - bulls);
        }
    }

    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 EX2 Score(\"1234\", \"1243\")", () => Console.WriteLine(M.Score("1234", "1243")), "22");
            StrCheck.T.Expect("B26 EX2 Score(\"5678\", \"1234\")", () => Console.WriteLine(M.Score("5678", "1234")), "0");
            StrCheck.T.Expect("B26 EX2 Score(\"1122\", \"2211\")", () => Console.WriteLine(M.Score("1122", "2211")), "4");
        }
    }
}

// ============================================================================
// Slide 21: exam question 3, IsValid / ValidCodes
// ============================================================================
namespace B26_EX3
{
    public static class M
    {
        public static bool IsValid(string s)
        {
            if (s.Length != 4)
                return false;
            for (int i = 0; i < 2; i++)
                if (s[i] < 'A' || s[i] > 'Z')
                    return false;
            for (int i = 2; i < 4; i++)
                if (s[i] < '0' || s[i] > '9')
                    return false;
            return true;
        }

        public static string[] ValidCodes(string[] codes)
        {
            int count = 0;
            for (int i = 0; i < codes.Length; i++)
                if (IsValid(codes[i]))
                    count++;
            string[] res = new string[count];
            int k = 0;
            for (int i = 0; i < codes.Length; i++)
                if (IsValid(codes[i]))
                {
                    res[k] = codes[i];
                    k++;
                }
            return res;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            string[] codes = { "AB12", "ab12", "XY9", "QR77", "Z1Z1" };
            StrCheck.T.Expect("B26 EX3 ValidCodes(codes).Length", () => Console.WriteLine(M.ValidCodes(codes).Length), "2");
            StrCheck.T.Expect("B26 EX3 ValidCodes(codes) cells", () =>
            {
                string[] r = M.ValidCodes(codes);
                for (int i = 0; i < r.Length; i++)
                    Console.WriteLine(r[i]);
            }, "AB12\nQR77");
        }
    }
}

// ============================================================================
// Slide 22: quiz 2
// ============================================================================
namespace B26_S22
{
    public static class Check
    {
        public static void Run()
        {
            StrCheck.T.Expect("B26 S22 quiz2 \"abc\"[1] + 1", () => Console.WriteLine("abc"[1] + 1), "99");
        }
    }
}

// ============================================================================
// Homework sheet
// ============================================================================
namespace B26_HW
{
    public static class M
    {
        // HW02
        public static int CountVowels(string s)
        {
            int count = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if ("aeiou".IndexOf(s[i]) != -1)
                    count++;
            }
            return count;
        }

        // HW04
        public static string Mix(string a, string b)
        {
            string res = "";
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == b[i])
                    res = res + a[i];
                else
                    res = res + "*";
            }
            return res;
        }

        // HW05
        public static bool Foo(string s)
        {
            if (s.Length % 2 != 0)
                return false;
            int h = s.Length / 2;
            for (int i = 0; i < h; i++)
            {
                if (s[i] != s[i + h])
                    return false;
            }
            return true;
        }

        // HW06
        public static string TitleCase(string s)
        {
            string res = "";
            for (int i = 0; i < s.Length; i++)
            {
                string one = s.Substring(i, 1);
                if (i == 0 || s[i - 1] == ' ')
                    res = res + one.ToUpper();
                else
                    res = res + one;
            }
            return res;
        }

        // HW07
        public static int CountSameEnds(string[] words)
        {
            int count = 0;
            for (int i = 0; i < words.Length; i++)
            {
                string w = words[i].ToLower();
                if (w[0] == w[w.Length - 1])
                    count++;
            }
            return count;
        }

        // HW08
        public static bool IsStrong(string p)
        {
            if (p.Length < 6)
                return false;
            bool up = false, low = false, dig = false;
            for (int i = 0; i < p.Length; i++)
            {
                char c = p[i];
                if (c >= 'A' && c <= 'Z') up = true;
                else if (c >= 'a' && c <= 'z') low = true;
                else if (c >= '0' && c <= '9') dig = true;
            }
            return up && low && dig;
        }

        public static string[] StrongOnly(string[] list)
        {
            int count = 0;
            for (int i = 0; i < list.Length; i++)
            {
                if (IsStrong(list[i]))
                    count++;
            }
            string[] res = new string[count];
            int k = 0;
            for (int i = 0; i < list.Length; i++)
            {
                if (IsStrong(list[i]))
                {
                    res[k] = list[i];
                    k++;
                }
            }
            return res;
        }

        // HW09
        public static char MostCommon(string s)
        {
            string t = s.ToLower();
            int[] count = new int[26];
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] >= 'a' && t[i] <= 'z')
                    count[t[i] - 'a']++;
            }
            int best = 0;
            for (int k = 1; k < 26; k++)
            {
                if (count[k] > count[best])
                    best = k;
            }
            return (char)('a' + best);
        }

        // HW10 (loop version)
        public static bool IsRotation(string a, string b)
        {
            if (a.Length != b.Length)
                return false;
            int n = a.Length;
            for (int k = 0; k < n; k++)       // try every shift k
            {
                bool ok = true;
                for (int i = 0; i < n && ok; i++)
                {
                    if (b[i] != a[(i + k) % n])
                        ok = false;
                }
                if (ok)
                    return true;
            }
            return n == 0;
        }

        // HW10 (short version from the note)
        public static bool IsRotationShort(string a, string b)
        {
            return a.Length == b.Length && (a + a).IndexOf(b) != -1;
        }
    }

    public static class Check
    {
        public static void Run()
        {
            // HW01
            StrCheck.T.Expect("B26 HW01 Code2Win counts", () =>
            {
                string s = "Code2Win";
                int a = 0, b = 0;
                for (int i = 0; i < s.Length; i++)
                {
                    if (s[i] >= 'A' && s[i] <= 'Z')
                        a++;
                    else if (s[i] >= 'a' && s[i] <= 'z')
                        b++;
                }
                Console.WriteLine(a + " " + b);
            }, "2 5");

            // HW02
            StrCheck.T.Expect("B26 HW02 CountVowels(\"education\")", () => Console.WriteLine(M.CountVowels("education")), "5");
            StrCheck.T.Expect("B26 HW02 CountVowels(\"rhythm\")", () => Console.WriteLine(M.CountVowels("rhythm")), "0");

            // HW03
            string s3 = "B7x";
            StrCheck.T.Expect("B26 HW03 (a) s[1] - '0'", () => Console.WriteLine(s3[1] - '0'), "7");
            StrCheck.T.Expect("B26 HW03 (b) s[0] in A..Z", () => Console.WriteLine(s3[0] >= 'A' && s3[0] <= 'Z'), "True");
            StrCheck.T.Expect("B26 HW03 (c) s.Substring(2, 1).ToUpper()", () => Console.WriteLine(s3.Substring(2, 1).ToUpper()), "X");
            StrCheck.T.Expect("B26 HW03 (d) s[0] + s[2]", () => Console.WriteLine(s3[0] + s3[2]), "186");
            StrCheck.T.Expect("B26 HW03 (e) \"\" + s[0] + s[2]", () => Console.WriteLine("" + s3[0] + s3[2]), "Bx");
            StrCheck.T.Expect("B26 HW03 note (int)'B'", () => Console.WriteLine((int)'B'), "66");
            StrCheck.T.Expect("B26 HW03 note (int)'x'", () => Console.WriteLine((int)'x'), "120");

            // HW04
            StrCheck.T.Expect("B26 HW04 Mix(\"table\", \"cable\")", () => Console.WriteLine(M.Mix("table", "cable")), "*able");
            StrCheck.T.Expect("B26 HW04 Mix(\"abcd\", \"abdc\")", () => Console.WriteLine(M.Mix("abcd", "abdc")), "ab**");

            // HW05
            StrCheck.T.Expect("B26 HW05 (a) Foo(\"abcabc\")", () => Console.WriteLine(M.Foo("abcabc")), "True");
            StrCheck.T.Expect("B26 HW05 (b) Foo(\"abba\")", () => Console.WriteLine(M.Foo("abba")), "False");
            StrCheck.T.Expect("B26 HW05 (c) Foo(\"abcab\")", () => Console.WriteLine(M.Foo("abcab")), "False");

            // HW06
            StrCheck.T.Expect("B26 HW06 TitleCase(\"hello big world\")", () => Console.WriteLine(M.TitleCase("hello big world")), "Hello Big World");
            StrCheck.T.Expect("B26 HW06 TitleCase(\"a b\")", () => Console.WriteLine(M.TitleCase("a b")), "A B");

            // HW07
            string[] w7 = { "Anna", "level", "sky", "Bob", "x" };
            StrCheck.T.Expect("B26 HW07 CountSameEnds", () => Console.WriteLine(M.CountSameEnds(w7)), "4");

            // HW08
            string[] list8 = { "abc123", "Abc123", "PASSWORD1", "Go2Win!", "aB3" };
            StrCheck.T.Expect("B26 HW08 StrongOnly(list).Length", () => Console.WriteLine(M.StrongOnly(list8).Length), "2");
            StrCheck.T.Expect("B26 HW08 StrongOnly(list) cells", () =>
            {
                string[] r = M.StrongOnly(list8);
                for (int i = 0; i < r.Length; i++)
                    Console.WriteLine(r[i]);
            }, "Abc123\nGo2Win!");

            // HW09
            StrCheck.T.Expect("B26 HW09 MostCommon(\"banana\")", () => Console.WriteLine(M.MostCommon("banana")), "a");
            StrCheck.T.Expect("B26 HW09 MostCommon(\"Hello World\")", () => Console.WriteLine(M.MostCommon("Hello World")), "l");

            // HW10 (both versions, four examples each)
            StrCheck.T.Expect("B26 HW10 loop (\"abcde\", \"cdeab\")", () => Console.WriteLine(M.IsRotation("abcde", "cdeab")), "True");
            StrCheck.T.Expect("B26 HW10 loop (\"abcde\", \"abced\")", () => Console.WriteLine(M.IsRotation("abcde", "abced")), "False");
            StrCheck.T.Expect("B26 HW10 loop (\"aa\", \"aa\")", () => Console.WriteLine(M.IsRotation("aa", "aa")), "True");
            StrCheck.T.Expect("B26 HW10 loop (\"abc\", \"abcabc\")", () => Console.WriteLine(M.IsRotation("abc", "abcabc")), "False");
            StrCheck.T.Expect("B26 HW10 short (\"abcde\", \"cdeab\")", () => Console.WriteLine(M.IsRotationShort("abcde", "cdeab")), "True");
            StrCheck.T.Expect("B26 HW10 short (\"abcde\", \"abced\")", () => Console.WriteLine(M.IsRotationShort("abcde", "abced")), "False");
            StrCheck.T.Expect("B26 HW10 short (\"aa\", \"aa\")", () => Console.WriteLine(M.IsRotationShort("aa", "aa")), "True");
            StrCheck.T.Expect("B26 HW10 short (\"abc\", \"abcabc\")", () => Console.WriteLine(M.IsRotationShort("abc", "abcabc")), "False");
        }
    }
}

// ============================================================================
// Test harness
// ============================================================================
namespace StrCheck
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

        // Runs one example block; an exception OUTSIDE an Expect is reported as a FAIL.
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
            T.Section("B26 S04", B26_S04.Check.Run);
            T.Section("B26 S05", B26_S05.Check.Run);
            T.Section("B26 S06", B26_S06.Check.Run);
            T.Section("B26 S07", B26_S07.Check.Run);
            T.Section("B26 S08", B26_S08.Check.Run);
            T.Section("B26 S09", B26_S09.Check.Run);
            T.Section("B26 S10", B26_S10.Check.Run);
            T.Section("B26 S02/S11/S12/S13", B26_Bulls.Check.Run);
            T.Section("B26 S14", B26_S14.Check.Run);
            T.Section("B26 S15", B26_S15.Check.Run);
            T.Section("B26 S16/S17", B26_S16.Check.Run);
            T.Section("B26 S18", B26_S18.Check.Run);
            T.Section("B26 EX1", B26_EX1.Check.Run);
            T.Section("B26 EX2", B26_EX2.Check.Run);
            T.Section("B26 EX3", B26_EX3.Check.Run);
            T.Section("B26 S22", B26_S22.Check.Run);
            // homework sheet
            T.Section("B26 HW", B26_HW.Check.Run);

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("SUMMARY b26.cs: " + T.Passed + " passed, " + T.Failed + " failed (expected 79 checks)");
        }
    }
}

// ============================================================================
// COMPILE-ERROR CLAIMS (check manually): each line below should NOT compile.
// COMPILE-ERROR CLAIMS (check manually): B26 S18 row 1   s[0] = 'X';          — string indexer is read-only (CS0200).
// COMPILE-ERROR CLAIMS (check manually): B26 S18 row 2   if (s[i] == "a")     — char compared with string (CS0019).
// COMPILE-ERROR CLAIMS (check manually): B26 S10 quiz1 option 4 "char + string is a compile error" is a WRONG option (it compiles; checked by S10).
//
// NOT CHECKED (no concrete runnable line / no claimed output):
//   B26 S05/S06/S07/S11/S14 trace-table intermediate cells — the final value of each table IS checked.
//   B26 S18 row 3 (c >= 'a' || c <= 'z' is always true) — reasoning only.
//   Quiz wrong options — not claims.
// SKIPPED: none.
