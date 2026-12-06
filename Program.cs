using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine($"Environment.ProcessorCount = {Environment.ProcessorCount}");
        Console.WriteLine();

        int[] counts = { 1, 2, 4, 8, 16 };

        for (int i = 0; i < counts.Length; i++)
        {
            double load = MeasureLoad(counts[i], 3000);
            Console.WriteLine($"Потоков: {counts[i]}, загрузка CPU примерно {load:F0}%");
        }
    }

    static double MeasureLoad(int threadCount, int milliseconds)
    {
        Process process = Process.GetCurrentProcess();
        TimeSpan cpuBefore = process.TotalProcessorTime;

        Stopwatch sw = Stopwatch.StartNew();
        Thread[] threads = new Thread[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            threads[i] = new Thread(() => Busy(milliseconds));
            threads[i].Start();
        }

        for (int i = 0; i < threadCount; i++)
        {
            threads[i].Join();
        }

        sw.Stop();
        TimeSpan cpuAfter = process.TotalProcessorTime;

        double cpuMs = (cpuAfter - cpuBefore).TotalMilliseconds;
        double wallMs = sw.Elapsed.TotalMilliseconds;

        return cpuMs / wallMs / Environment.ProcessorCount * 100;
    }

    static void Busy(int milliseconds)
    {
        double sum = 0;
        Stopwatch sw = Stopwatch.StartNew();

        while (sw.ElapsedMilliseconds < milliseconds)
        {
            for (int i = 0; i < 10000; i++)
            {
                sum += Math.Sqrt(i);
            }
        }

        if (sum < 0)
        {
            Console.WriteLine(sum);
        }
    }
}
