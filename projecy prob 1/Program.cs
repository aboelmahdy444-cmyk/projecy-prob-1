using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        int n = data.Length;

        Array.Sort(data);

        
        double mean = data.Average();

       
        double median = GetMedian(data);

        
        int mode = data
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .First().Key;

        double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();

       
        double stdDev = Math.Sqrt(variance);

        
        int range = data.Max() - data.Min();

        
        double q2 = median; 
        double q1 = GetMedian(data.Take(n / 2).ToArray());
        double q3 = GetMedian(data.Skip((n + 1) / 2).ToArray());

        double iqr = q3 - q1;

        
        double p20 = GetPercentile(data, 20);
        double p50 = GetPercentile(data, 50);

        double sumDeviations = data.Select(x => x - mean).Sum();

        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Mode = " + mode);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("Standard Deviation = " + stdDev);
        Console.WriteLine("Range = " + range);

        Console.WriteLine("Q1 = " + q1);
        Console.WriteLine("Q2 = " + q2);
        Console.WriteLine("Q3 = " + q3);

        Console.WriteLine("IQR = " + iqr);

        Console.WriteLine("P20 = " + p20);
        Console.WriteLine("P50 = " + p50);

        Console.WriteLine("Sum of Deviations = " + sumDeviations);
    }

    static double GetMedian(int[] arr)
    {
        int n = arr.Length;
        if (n % 2 == 0)
            return (arr[n / 2 - 1] + arr[n / 2]) / 2.0;
        else
            return arr[n / 2];
    }

    static double GetPercentile(int[] arr, int percentile)
    {
        double index = (percentile / 100.0) * (arr.Length - 1);
        int lower = (int)Math.Floor(index);
        int upper = (int)Math.Ceiling(index);

        if (lower == upper)
            return arr[lower];

        return arr[lower] + (index - lower) * (arr[upper] - arr[lower]);
    }
}