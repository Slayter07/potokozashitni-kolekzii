using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        var lines = new List<string>
        {
            "hello world hello",
            "world of code",
            "hello code world",
            "code code hello"
        };

        var dict = new ConcurrentDictionary<string, int>();

        Parallel.ForEach(lines, line =>
        {
            var words = line.Split(' ');
            foreach (var word in words)
            {
                dict.AddOrUpdate(word, 1, (k, v) => v + 1);
            }
        });

        Console.WriteLine("TOП - 5:");
        foreach (var item in dict.OrderByDescending(x => x.Value).Take(5))
            Console.WriteLine($"{item.Key} - {item.Value}");

        // 2
        var logger = new OperationLogger();

        var tasks = Enumerable.Range(1, 5).Select(i => Task.Run(() =>
        {
            for (int j = 1; j <= 5; j++)
                logger.Log($"[Thread {i}] сделал {j}");
        }));

        await Task.WhenAll(tasks);

        Console.WriteLine("\nLOGS:");
        logger.Print();

        // 3
        var bag = new ConcurrentBag<int>();

        var tasks2 = Enumerable.Range(1, 10).Select(_ => Task.Run(() =>
        {
            var rnd = new Random();
            for (int i = 0; i < 100; i++)
                bag.Add(rnd.Next(1, 51));
        }));

        await Task.WhenAll(tasks2);

        var result = bag.GroupBy(x => x)
                        .Where(g => g.Count() > 20)
                        .OrderByDescending(g => g.Count());

        Console.WriteLine("\nЧисла > 20 раз:");
        foreach (var g in result)
            Console.WriteLine($"{g.Key} - {g.Count()}");

        // 11
        var numbers = Enumerable.Range(1, 1_000_000).ToList();

        var sw1 = Stopwatch.StartNew();
        var primes1 = numbers.Where(IsPrime).ToList();
        sw1.Stop();

        var sw2 = Stopwatch.StartNew();
        var primes2 = numbers.AsParallel().Where(IsPrime).ToList();
        sw2.Stop();

        Console.WriteLine($"\nПростые: {primes1.Count}");
        Console.WriteLine($"LINQ: {sw1.ElapsedMilliseconds} мс");
        Console.WriteLine($"PLINQ: {sw2.ElapsedMilliseconds} мс");
        Console.WriteLine($"Прискоренные: {(double)sw1.ElapsedMilliseconds / sw2.ElapsedMilliseconds:F2}x");

        // 12
        var list = Enumerable.Range(1, 100).Select(i => $" text {i} ").ToList();

        var normal = list.Select((x, i) => $"{i}: {x.Trim().ToUpper()}").ToList();

        var plinqWrong = list.AsParallel()
            .Select((x, i) => $"{i}: {x.Trim().ToUpper()}")
            .ToList();

        var plinqCorrect = list.AsParallel().AsOrdered()
            .Select((x, i) => $"{i}: {x.Trim().ToUpper()}")
            .ToList();

        Console.WriteLine("\nОдинаковый порядок AsOrdered?: " + normal.SequenceEqual(plinqWrong));
        Console.WriteLine("порядок одинаковый AsOrdered?: " + normal.SequenceEqual(plinqCorrect));
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++)
            if (n % i == 0) return false;
        return true;
    }
}

// 2
class OperationLogger
{
    private ConcurrentStack<string> stack = new ConcurrentStack<string>();

    public void Log(string msg)
    {
        stack.Push(msg);
    }

    public void Print()
    {
        while (!stack.IsEmpty)
        {
            string[] batch = new string[3];
            int count = stack.TryPopRange(batch);

            for (int i = 0; i < count; i++)
                Console.WriteLine(batch[i]);
        }
    }
}