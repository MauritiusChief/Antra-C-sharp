using System;
using System.Numerics;

namespace HelloWorldApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Simple switch-driven runner. Pass an argument or choose from the menu.
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string choice = args != null && args.Length > 0 ? args[0] : PromptChoice();

            switch (choice?.ToLowerInvariant())
            {
                case "hello":
                case "0":
                    Console.WriteLine("Hello, World!");
                    break;

                case "types":
                case "1":
                    UnderstandingTypes.Run();
                    break;

                case "centuries":
                case "2":
                    CenturiesConverter.Run();
                    break;

                case "fizzbuzz":
                case "3":
                    FizzBuzzExercise.Run();
                    break;

                case "byteloo p": // fallback in case of typo
                case "byte-loop":
                case "loop-overflow":
                case "4":
                    ByteLoopDemo.Run();
                    break;

                case "guess":
                case "5":
                    GuessNumber.Run();
                    break;

                case "pyramid":
                case "6":
                    PyramidPrinter.Run();
                    break;

                case "birthday":
                case "7":
                    BirthDateDays.Run();
                    break;

                case "greet":
                case "8":
                    TimeGreeting.Run();
                    break;

                case "count24":
                case "9":
                    CountIncrements.Run();
                    break;

                case "arr-copy":
                case "10":
                    ArrayCopyDemo.Run();
                    break;

                case "list-manager":
                case "11":
                    ListManager.Run();
                    break;

                case "primes":
                case "12":
                    PrimesInRange.Run();
                    break;

                case "rotate-sum":
                case "13":
                    RotateAndSum.Run();
                    break;

                case "longest-equals":
                case "14":
                    LongestEqualSequence.Run();
                    break;

                case "most-frequent":
                case "15":
                    MostFrequentNumber.Run();
                    break;

                case "str-reverse":
                case "16":
                    ReverseStringWays.Run();
                    break;

                case "words-reverse":
                case "17":
                    ReverseWordsPreservePunct.Run();
                    break;

                case "palindromes":
                case "18":
                    PalindromesExtractor.Run();
                    break;

                case "url-parse":
                case "19":
                    UrlParser.Run();
                    break;

                default:
                    Console.WriteLine("Unknown choice. Rerun and pick a valid option.");
                    break;
            }
        }

        static string PromptChoice()
        {
            Console.WriteLine("Select which program to run:");
            Console.WriteLine(" 0) hello        — Hello, World!");
            Console.WriteLine(" 1) types        — UnderstandingTypes");
            Console.WriteLine(" 2) centuries    — CenturiesConverter");
            Console.WriteLine(" 3) fizzbuzz     — FizzBuzzExercise (1..100)");
            Console.WriteLine(" 4) byte-loop    — Overflow demo & warning");
            Console.WriteLine(" 5) guess        — Guess the number (1..3)");
            Console.WriteLine(" 6) pyramid      — Print a pyramid");
            Console.WriteLine(" 7) birthday     — Days alive & next 10,000-day anniversary");
            Console.WriteLine(" 8) greet        — Time-of-day greeting (if-only)");
            Console.WriteLine(" 9) count24      — Count to 24 by 1/2/3/4");
            Console.WriteLine("10) arr-copy     — Copy an array (manual loop)");
            Console.WriteLine("11) list-manager — Interactive +/−/-- list manager");
            Console.WriteLine("12) primes       — FindPrimesInRange");
            Console.WriteLine("13) rotate-sum   — Rotate array right k times and sum");
            Console.WriteLine("14) longest-equals — Longest sequence of equal elements");
            Console.WriteLine("15) most-frequent — Most frequent number (leftmost tie-break)");
            Console.WriteLine("16) str-reverse  — Reverse string (2 ways)");
            Console.WriteLine("17) words-reverse — Reverse words, keep punctuation/spaces");
            Console.WriteLine("18) palindromes  — Extract unique palindromes, sorted");
            Console.WriteLine("19) url-parse    — Parse [protocol]://[server]/[resource]");
            Console.Write("Enter choice (number or keyword): ");
            return Console.ReadLine();
        }
    }

    class TypeChoice
    {
        enum Gender { Male, Female, PreferNotToAnswer }

        static void Choices()
        {
            // 1. What type would you choose for the following “numbers”?

            // A person's telephone number
            string telephoneNumber = "+1-555-123-4567";

            // A person's height
            double height = 175.5; // 厘米

            // A person's age
            int age = 25;

            // A person's gender
            Gender gender = Gender.Male;

            // A person's salary
            decimal salary = 75000.50m;

            // A book's ISBN
            string isbn = "978-3-16-148410-0";

            // A book's price
            decimal price = 29.99m;

            // A book's shipping weight
            double weight = 1.5; // kg

            // A country's population
            int population = 1400000000;

            // The number of stars in the universe
            string stars = "1000000000000000000000000";

            // The number of employees in small/medium businesses
            int employeeCount = 50000;

            // 2. Value vs reference; boxing/unboxing — quick demo
            int a = 10;
            int b = a; // copy
            b = 20;
            Console.WriteLine(a); // a is still 10

            int[] array1 = new int[] { 1, 2, 3 };
            int[] array2 = array1; // reference copy
            array2[0] = 100;
            Console.WriteLine(array1[0]); // becomes 100

            int value = 42; // boxing/unboxing
            object boxed = value; // boxing
            int unboxed = (int)boxed; // unboxing

            // 3. Managed vs unmanaged resources: managed are GC-tracked; unmanaged must be manually released (IDisposable / finalizers / SafeHandle).
            // 4. GC purpose: automatic memory management, reclaiming unreachable objects, compacting generations, reducing leaks.
        }
    }

    static class UnderstandingTypes
    {
        public static void Run()
        {
            Console.WriteLine("Number type sizes and ranges (bytes / min / max)\n");
            PrintRow("sbyte", sizeof(sbyte), sbyte.MinValue, sbyte.MaxValue);
            PrintRow("byte", sizeof(byte), byte.MinValue, byte.MaxValue);
            PrintRow("short", sizeof(short), short.MinValue, short.MaxValue);
            PrintRow("ushort", sizeof(ushort), ushort.MinValue, ushort.MaxValue);
            PrintRow("int", sizeof(int), int.MinValue, int.MaxValue);
            PrintRow("uint", sizeof(uint), uint.MinValue, uint.MaxValue);
            PrintRow("long", sizeof(long), long.MinValue, long.MaxValue);
            PrintRow("ulong", sizeof(ulong), ulong.MinValue, ulong.MaxValue);
            PrintRow("float", sizeof(float), float.MinValue, float.MaxValue);
            PrintRow("double", sizeof(double), double.MinValue, double.MaxValue);
            PrintRow("decimal", sizeof(decimal), decimal.MinValue, decimal.MaxValue);
        }

        static void PrintRow<T>(string name, int bytes, T min, T max)
        {
            // Composite Formatting + alignment
            Console.WriteLine("{0,-8} {1,5} bytes  min = {2,28}  max = {3,28}", name, bytes, min, max);
        }
    }

    static class CenturiesConverter
    {
        public static void Run()
        {
            Console.Write("Enter centuries (integer): ");
            if (!int.TryParse(Console.ReadLine(), out int centuries) || centuries < 0)
            {
                Console.WriteLine("Please enter a non-negative integer.");
                return;
            }

            // Use decimal to avoid rounding issues; assume 365.24 days per year as in example
            decimal years = centuries * 100m;
            decimal daysExact = years * 365.24m; // matches sample outputs
            BigInteger days = new(Math.Floor(daysExact));
            BigInteger hours = days * 24;
            BigInteger minutes = hours * 60;
            BigInteger seconds = minutes * 60;
            BigInteger milliseconds = seconds * 1000;
            BigInteger microseconds = milliseconds * 1000;
            BigInteger nanoseconds = microseconds * 1000;

            Console.WriteLine($"{centuries} centuries = {years} years = {days} days = {hours} hours = {minutes} minutes");
            Console.WriteLine($"= {seconds} seconds = {milliseconds} milliseconds = {microseconds} microseconds = {nanoseconds} nanoseconds");
        }
    }

        static class KnowledgeAnswers
    {
        /*
        1. int / 0 => throws System.DivideByZeroException at runtime.
        2. double / 0 => +∞, -∞, or NaN (IEEE 754) instead of exception.
        3. int overflow beyond range: in checked context => OverflowException; in default/unchecked => wraps two's complement.
        4. x = y++; uses old y then increments y; x = ++y; increments y first then assigns.
        5. break exits the nearest loop/switch; continue skips to next iteration; return exits the method entirely.
        6. for(init; condition; afterthought) — only the condition is required; init/afterthought optional.
        7. = assigns; == compares equality.
        8. for(; true; ); compiles; infinite empty loop.
        9. _ in a switch expression is the discard/wildcard pattern (match anything) and usually used as the default case.
        10. foreach enumerates types implementing IEnumerable (or generic IEnumerable<T>); the compiler looks for GetEnumerator()/MoveNext()/Current pattern.
        */
    }

    static class FizzBuzzExercise
    {
        public static void Run()
        {
            for (int i = 1; i <= 100; i++)
            {
                bool fizz = i % 3 == 0;
                bool buzz = i % 5 == 0;
                if (fizz && buzz) Console.WriteLine("fizzbuzz");
                else if (fizz) Console.WriteLine("fizz");
                else if (buzz) Console.WriteLine("buzz");
                else Console.WriteLine(i);
            }
        }
    }

    static class ByteLoopDemo
    {
        public static void Run()
        {
            Console.WriteLine("WARNING: 'i' is a byte (0..255) and will overflow back to 0 after 255.\nThis makes i < max (500) always true, causing an infinite loop (prints 0..255 repeatedly).\nPress Ctrl+C to stop if you run a similar loop.\n");
        }
    }

    static class GuessNumber
    {
        public static void Run()
        {
            int correctNumber = new Random().Next(3) + 1; // 1..3
            Console.Write("Guess a number between 1 and 3: ");
            if (!int.TryParse(Console.ReadLine(), out int guessedNumber))
            {
                Console.WriteLine("Please enter an integer.");
                return;
            }

            if (guessedNumber < 1 || guessedNumber > 3)
            {
                Console.WriteLine("Your guess is out of range (valid: 1..3).");
            }
            else if (guessedNumber < correctNumber)
            {
                Console.WriteLine("Too low!");
            }
            else if (guessedNumber > correctNumber)
            {
                Console.WriteLine("Too high!");
            }
            else
            {
                Console.WriteLine("Correct!");
            }
        }
    }

    static class PyramidPrinter
    {
        public static void Run()
        {
            // Height 5, as in the example
            int lines = 5;
            for (int row = 0; row < lines; row++)
            {
                int stars = row * 2 + 1;
                int spaces = (lines - 1) - row;

                for (int s = 0; s < spaces; s++) Console.Write(' ');
                for (int a = 0; a < stars; a++) Console.Write('*');
                Console.WriteLine();
            }
        }
    }

    static class BirthDateDays
    {
        public static void Run()
        {
            Console.Write("Enter your birth date (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime birth))
            {
                Console.WriteLine("Invalid date.");
                return;
            }
            DateTime today = DateTime.Today;
            if (birth > today)
            {
                Console.WriteLine("Birth date cannot be in the future.");
                return;
            }

            int daysAlive = (today - birth).Days;
            Console.WriteLine($"You are {daysAlive:N0} days old.");

            int daysToNextAnniversary = 10000 - (daysAlive % 10000);
            DateTime nextAnniversary = today.AddDays(daysToNextAnniversary);
            Console.WriteLine($"Your next 10,000-day anniversary is in {daysToNextAnniversary:N0} days on {nextAnniversary:yyyy-MM-dd}.");
        }
    }

    static class TimeGreeting
    {
        public static void Run()
        {
            // Use only if (no else/switch)
            DateTime now = DateTime.Now;
            int hour = now.Hour; // 0..23

            if (hour >= 5 && hour < 12) Console.WriteLine("Good Morning");
            if (hour >= 12 && hour < 17) Console.WriteLine("Good Afternoon");
            if (hour >= 17 && hour < 22) Console.WriteLine("Good Evening");
            if (hour >= 22 || hour < 5) Console.WriteLine("Good Night");
        }
    }

    static class CountIncrements
    {
        public static void Run()
        {
            for (int outer = 1; outer <= 4; outer++)
            {
                for (int inner = 0; inner <= 24; inner += outer)
                {
                    if (inner > 0) Console.Write(',');
                    Console.Write(inner);
                }
                Console.WriteLine();
            }
        }
    }
    static class ArrayAndStringKnowledgeAnswers
    {
        /*
        1) String vs StringBuilder?
           - Strings are immutable
           - For extensive/iterative concatenation within loops or multiple Append operations, use StringBuilder to avoid creating numerous temporary strings and reducing GC pressure.
        2) Base class for all arrays?
           - System.Array.
        3) How to sort an array?
           - Array.Sort(arr); Optional comparer: Array.Sort(arr, comparer).
        4) Property to get total number of array elements?
           - Length (note vs. Rank indicates number of dimensions).
        5) Can System.Array store multiple data types?
           - The element type of a single array instance is fixed. If declared as object[] or an array of a base class/interface, it can hold different runtime types; strongly typed arrays like int[] or string[] cannot.
        6) Array.CopyTo() vs Array.Clone()?
           - CopyTo(target, index) copies elements from the current array to an existing target array (starting at index). The target must be pre-allocated with sufficient capacity; it performs a shallow copy of element references/values.
           - Clone() returns a new array object of the same length and element type (shallow copy). The caller must cast it back to a specific array type.
        */
    }

    static class ArrayCopyDemo
    {
        public static void Run()
        {
            int[] src = new int[10];
            for (int i = 0; i < src.Length; i++) src[i] = (i + 1) * 10;

            int[] dst = new int[src.Length];
            for (int i = 0; i < src.Length; i++) dst[i] = src[i];

            Console.WriteLine("src: " + string.Join(", ", src));
            Console.WriteLine("dst: " + string.Join(", ", dst));
        }
    }

    static class ListManager
    {
        public static void Run()
        {
            var list = new System.Collections.Generic.List<string>();
            while (true)
            {
                Console.WriteLine("Enter command (+ item, - item, or -- to clear):");
                string? line = Console.ReadLine();
                if (line == null) continue;
                line = line.Trim();

                if (line == "--")
                {
                    list.Clear();
                }
                else if (line.StartsWith("+ "))
                {
                    var item = line.Substring(2);
                    if (!string.IsNullOrWhiteSpace(item)) list.Add(item);
                }
                else if (line.StartsWith("- "))
                {
                    var item = line.Substring(2);
                    list.Remove(item);
                }
                else if (string.Equals(line, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
                Console.WriteLine("Current: [" + string.Join(", ", list) + "]");
            }
        }
    }

    static class PrimesInRange
    {
        public static void Run()
        {
            Console.Write("Enter start and end (e.g., 5 50): ");
            var parts = (Console.ReadLine() ?? "").Split([' ','	'], StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 || !int.TryParse(parts[0], out int a) || !int.TryParse(parts[1], out int b))
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            var arr = FindPrimesInRange(Math.Min(a,b), Math.Max(a,b));
            Console.WriteLine(string.Join(", ", arr));
        }

        public static int[] FindPrimesInRange(int startNum, int endNum)
        {
            if (endNum < 2 || endNum < startNum) return Array.Empty<int>();
            startNum = Math.Max(startNum, 2);
            int n = endNum;
            var isComposite = new bool[n + 1];
            for (int p = 2; p * p <= n; p++)
                if (!isComposite[p])
                    for (int m = p * p; m <= n; m += p) isComposite[m] = true;
            var list = new System.Collections.Generic.List<int>();
            for (int i = startNum; i <= n; i++) if (!isComposite[i]) list.Add(i);
            return list.ToArray();
        }
    }

    static class RotateAndSum
    {
        public static void Run()
        {
            Console.WriteLine("Enter array of ints (space-separated):");
            int[] arr = ParseIntArray(Console.ReadLine());
            Console.Write("Enter k: ");
            if (!int.TryParse(Console.ReadLine(), out int k)) { Console.WriteLine("Invalid k"); return; }
            if (arr.Length == 0 || k <= 0) { Console.WriteLine(string.Join(" ", new int[arr.Length])); return; }

            int n = arr.Length;
            var sum = new int[n];
            int[] temp = (int[])arr.Clone();
            for (int r = 1; r <= k; r++)
            {
                RotateRightByOne(temp);
                for (int i = 0; i < n; i++) sum[i] += temp[i];
            }
            Console.WriteLine(string.Join(" ", sum));
        }

        static int[] ParseIntArray(string? line)
        {
            if (string.IsNullOrWhiteSpace(line)) return Array.Empty<int>();
            var parts = line.Split([' ','	'], StringSplitOptions.RemoveEmptyEntries);
            var res = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++) res[i] = int.Parse(parts[i]);
            return res;
        }

        static void RotateRightByOne(int[] a)
        {
            if (a.Length == 0) return;
            int last = a[^1];
            for (int i = a.Length - 1; i > 0; i--) a[i] = a[i - 1];
            a[0] = last;
        }
    }

    static class LongestEqualSequence
    {
        public static void Run()
        {
            Console.WriteLine("Enter array of ints (space-separated):");
            var a = (Console.ReadLine() ?? "").Split([' ','	'], StringSplitOptions.RemoveEmptyEntries);
            if (a.Length == 0) { Console.WriteLine(); return; }
            int[] arr = Array.ConvertAll(a, int.Parse);

            int bestLen = 1, bestStart = 0;
            int curLen = 1;
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] == arr[i - 1]) curLen++;
                else { if (curLen > bestLen) { bestLen = curLen; bestStart = i - curLen; } curLen = 1; }
            }
            if (curLen > bestLen) { bestLen = curLen; bestStart = arr.Length - curLen; }

            var slice = new int[bestLen];
            Array.Copy(arr, bestStart, slice, 0, bestLen);
            Console.WriteLine(string.Join(" ", slice));
        }
    }

    static class MostFrequentNumber
    {
        public static void Run()
        {
            Console.WriteLine("Enter array of ints (space-separated):");
            var parts = (Console.ReadLine() ?? "").Split(new[]{' ','	'}, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) { Console.WriteLine("Empty input"); return; }
            int[] arr = Array.ConvertAll(parts, int.Parse);

            var freq = new System.Collections.Generic.Dictionary<int, int>();
            int bestNum = arr[0], bestCount = 0, firstIndexOfBest = 0;
            var firstIndex = new System.Collections.Generic.Dictionary<int, int>();

            for (int i = 0; i < arr.Length; i++)
            {
                int v = arr[i];
                if (!freq.TryGetValue(v, out int value)) { value = 0; freq[v] = value; firstIndex[v] = i; }
                freq[v] = ++value;
                int c = value;
                if (c > bestCount || (c == bestCount && firstIndex[v] < firstIndexOfBest))
                {
                    bestCount = c; bestNum = v; firstIndexOfBest = firstIndex[v];
                }
            }
            Console.WriteLine($"The number {bestNum} is the most frequent (occurs {bestCount} times)");
        }
    }

    // === Practice Strings ===
    static class ReverseStringWays
    {
        public static void Run()
        {
            Console.Write("Enter a string: ");
            string s = Console.ReadLine() ?? string.Empty;
            // Way 1: char array
            char[] chars = s.ToCharArray();
            Array.Reverse(chars);
            string reversed1 = new(chars);
            Console.WriteLine(reversed1);

            // Way 2: backward for-loop
            var sb = new System.Text.StringBuilder(s.Length);
            for (int i = s.Length - 1; i >= 0; i--) sb.Append(s[i]);
            Console.WriteLine(sb.ToString());
        }
    }

    static class ReverseWordsPreservePunct
    {
        static readonly char[] seps = ".,:;=()&[]\"'/!? ".ToCharArray();

        public static void Run()
        {
            Console.WriteLine("Enter a sentence:");
            string input = Console.ReadLine() ?? string.Empty;
            Console.WriteLine(Process(input));
        }

        public static string Process(string input)
        {
            // Tokenize into words and separators, then reverse only words.
            var tokens = new System.Collections.Generic.List<(bool isWord, string text)>();
            int i = 0;
            while (i < input.Length)
            {
                if (Array.IndexOf(seps, input[i]) >= 0)
                {
                    int j = i;
                    while (j < input.Length && Array.IndexOf(seps, input[j]) >= 0) j++;
                    tokens.Add((false, input.Substring(i, j - i)));
                    i = j;
                }
                else
                {
                    int j = i;
                    while (j < input.Length && Array.IndexOf(seps, input[j]) < 0) j++;
                    tokens.Add((true, input.Substring(i, j - i)));
                    i = j;
                }
            }
            var words = new System.Collections.Generic.List<string>();
            foreach (var (isWord, text) in tokens) if (isWord) words.Add(text);
            words.Reverse();

            var sb = new System.Text.StringBuilder(input.Length);
            int wi = 0;
            foreach (var (isWord, text) in tokens)
            {
                if (isWord) sb.Append(words[wi++]); else sb.Append(text);
            }
            return sb.ToString();
        }
    }

    static class PalindromesExtractor
    {
        public static void Run()
        {
            Console.WriteLine("Enter text:");
            string text = Console.ReadLine() ?? string.Empty;
            var list = Extract(text);
            Console.WriteLine(string.Join(", ", list));
        }

        public static System.Collections.Generic.List<string> Extract(string text)
        {
            var words = SplitWords(text);
            var set = new System.Collections.Generic.HashSet<string>(); // case-sensitive unique
            foreach (var w in words)
            {
                if (IsPalindrome(w)) set.Add(w);
            }
            var result = new System.Collections.Generic.List<string>(set);
            result.Sort(StringComparer.Ordinal);
            return result;
        }

        static bool IsPalindrome(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            int l = 0, r = s.Length - 1;
            while (l < r) { if (s[l++] != s[r--]) return false; }
            return true;
        }

        static System.Collections.Generic.IEnumerable<string> SplitWords(string text)
        {
            var seps = new System.Collections.Generic.HashSet<char>(" .,:;=()&[]\"'/!?	");
            int i = 0;
            while (i < text.Length)
            {
                while (i < text.Length && seps.Contains(text[i])) i++;
                int j = i;
                while (j < text.Length && !seps.Contains(text[j])) j++;
                if (j > i) yield return text.Substring(i, j - i);
                i = j;
            }
        }
    }

    static class UrlParser
    {
        public static void Run()
        {
            Console.WriteLine("Enter URL:");
            string url = Console.ReadLine() ?? string.Empty;
            var (protocol, server, resource) = Parse(url);
            Console.WriteLine($"[protocol] = \"{protocol}\"[server] = \"{server}\"[resource] = \"{resource}\"");
        }

        public static (string protocol, string server, string resource) Parse(string url)
        {
            string protocol = string.Empty, server = string.Empty, resource = string.Empty;

            int protoSep = url.IndexOf("://", StringComparison.Ordinal);
            int start = 0;
            if (protoSep >= 0)
            {
                protocol = url.Substring(0, protoSep);
                start = protoSep + 3;
            }

            int slash = url.IndexOf('/', start);
            if (slash >= 0)
            {
                server = url[start..slash];
                resource = url[(slash + 1)..];
            }
            else
            {
                server = url[start..];
            }

            return (protocol, server, resource);
        }
    }
}