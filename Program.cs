using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("=== Task 1: TimeInterval checks ===");

        var t1 = new TimeInterval("09:30-11:15");
        var t2 = new TimeInterval(9 * 60 + 30, 11 * 60 + 15);
        Console.WriteLine(t1);

        Console.WriteLine($"Equals: {t1.Equals(t2)}");
        Console.WriteLine($"==    : {t1 == t2}");

        var set = new HashSet<TimeInterval>();
        set.Add(t1);
        Console.WriteLine($"HashSet contains t2: {set.Contains(t2)}");

        Console.WriteLine($"t1[0]={t1[0]}, t1[1]={t1[1]}");
        Console.WriteLine($"t1[\"start\"]={t1[\"start\"]}, t1[\"END\"]={t1[\"END\"]}");

        try { Console.WriteLine(t1[2]); }
        catch (Exception ex) { Console.WriteLine($"Indexer int exception: {ex.GetType().Name}"); }

        try { Console.WriteLine(t1["middle"]); }
        catch (Exception ex) { Console.WriteLine($"Indexer string exception: {ex.GetType().Name}"); }

        var a = new TimeInterval("10:00-12:00");
        var b = new TimeInterval("11:30-13:00");
        var c = new TimeInterval("14:00-15:00");

        Console.WriteLine($"a+b = {a + b}");
        Console.WriteLine($"a*b = {a * b}");

        try { var x = a * c; Console.WriteLine(x); }
        catch (Exception ex) { Console.WriteLine($"a*c exception: {ex.GetType().Name}"); }

        int len = (int)t1;
        Console.WriteLine($"(int)t1 = {len} minutes");

        try { _ = new TimeInterval(100, 50); }
        catch (Exception ex) { Console.WriteLine($"Invalid bounds: {ex.GetType().Name}"); }

        try { _ = new TimeInterval("xx-yy"); }
        catch (Exception ex) { Console.WriteLine($"Invalid string: {ex.GetType().Name}"); }

        Console.WriteLine();
        Console.WriteLine("=== Task 2: Boxing vs Generics microbenchmark ===");

        int N = 2_000_000;
        int repeats = 6;

        var data = GenerateData(N);

        var aAvg = Benchmark("A) ArrayList", repeats, () => ScenarioArrayList(data));
        var bAvg = Benchmark("B) List<int>", repeats, () => ScenarioListInt(data));

        Console.WriteLine();
        Console.WriteLine("Average time (ms):");
        Console.WriteLine($"ArrayList: {aAvg:F2}");
        Console.WriteLine($"List<int>: {bAvg:F2}");

        Console.WriteLine();
        Console.WriteLine("Formatting example:");
        int xVal = 123;
        string s1 = string.Format("X={0}", xVal);
        string s2 = $"X={xVal}";
        Console.WriteLine($"{s1} | {s2}");
        Console.WriteLine("Note: string.Format(...) typically causes boxing for int because it takes object arguments.");
    }

    private static int[] GenerateData(int n)
    {
        var rnd = new Random(42);
        var arr = new int[n];
        for (int i = 0; i < n; i++)
            arr[i] = rnd.Next();
        return arr;
    }

    private static long ScenarioArrayList(int[] data)
    {
        var list = new ArrayList(data.Length);
        for (int i = 0; i < data.Length; i++)
            list.Add(data[i]);

        long sum = 0;
        for (int i = 0; i < list.Count; i++)
            sum += (int)list[i];

        return sum;
    }

    private static long ScenarioListInt(int[] data)
    {
        var list = new List<int>(data.Length);
        for (int i = 0; i < data.Length; i++)
            list.Add(data[i]);

        long sum = 0;
        for (int i = 0; i < list.Count; i++)
            sum += list[i];

        return sum;
    }

    private static double Benchmark(string name, int repeats, Func<long> action)
    {
        action(); // warmup (not counted)

        var times = new List<double>();

        for (int i = 0; i < repeats - 1; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var sw = Stopwatch.StartNew();
            long result = action();
            sw.Stop();

            if (result == long.MinValue) Console.WriteLine(result);
            times.Add(sw.Elapsed.TotalMilliseconds);
        }

        double avg = 0;
        foreach (var t in times) avg += t;
        avg /= times.Count;

        Console.WriteLine($"{name} runs (ms): {string.Join(", ", times.ConvertAll(v => v.ToString("F2")))}");
        return avg;
    }
}
