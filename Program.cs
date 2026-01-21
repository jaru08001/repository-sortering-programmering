using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        int[] sizes = { 100, 1000, 10000, 100000 };

        foreach (int size in sizes)
        {
            // Samma data till båda algoritmerna
            List<int> original = CreateList(size);
            List<int> bubbleList = new List<int>(original);
            List<int> mergeList = new List<int>(original);

            Console.WriteLine($"Antal tal: {size}");

            // Bubble Sort
            long bubbleTime = MeasureBubbleSort(bubbleList);
            Console.WriteLine($"Bubble Sort: {bubbleTime} ms");

            // Merge Sort
            long mergeTime = MeasureMergeSort(mergeList);
            Console.WriteLine($"Merge Sort: {mergeTime} ms\n");
        }
    }

    // ---------- Bubble Sort ----------
    static long MeasureBubbleSort(List<int> list)
    {
        Stopwatch sw = Stopwatch.StartNew();

        for (int i = 0; i < list.Count - 1; i++)
        {
            for (int j = 0; j < list.Count - 1; j++)
            {
                if (list[j] > list[j + 1])
                {
                    int temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }

        sw.Stop();
        return sw.ElapsedMilliseconds;
    }

    // ---------- Merge Sort ----------
    static long MeasureMergeSort(List<int> list)
    {
        Stopwatch sw = Stopwatch.StartNew();
        MergeSort(list, 0, list.Count - 1);
        sw.Stop();

        return sw.ElapsedMilliseconds;
    }

    static void MergeSort(List<int> list, int left, int right)
    {
        if (left < right)
        {
            int middle = (left + right) / 2;

            MergeSort(list, left, middle);
            MergeSort(list, middle + 1, right);
            Merge(list, left, middle, right);
        }
    }

    static void Merge(List<int> list, int left, int middle, int right)
    {
        int n1 = middle - left + 1;
        int n2 = right - middle;

        int[] L = new int[n1];
        int[] R = new int[n2];

        for (int i = 0; i < n1; i++)
            L[i] = list[left + i];
        for (int j = 0; j < n2; j++)
            R[j] = list[middle + 1 + j];

        int iL = 0, iR = 0, k = left;

        while (iL < n1 && iR < n2)
        {
            if (L[iL] <= R[iR])
            {
                list[k] = L[iL];
                iL++;
            }
            else
            {
                list[k] = R[iR];
                iR++;
            }
            k++;
        }

        while (iL < n1)
        {
            list[k] = L[iL];
            iL++;
            k++;
        }

        while (iR < n2)
        {
            list[k] = R[iR];
            iR++;
            k++;
        }
    }

    // ---------- Skapa lista ----------
    static List<int> CreateList(int size)
    {
        Random random = new Random();
        List<int> list = new List<int>();

        for (int i = 0; i < size; i++)
        {
            list.Add(random.Next(1, 100000));
        }

        return list;
    }
}





















/*using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        Random random = new Random();

        // Lägg till 100 slumpmässiga tal i listan
        for (int i = 0; i < 10; i++)
        {
            numbers.Add(random.Next(1, 1000));
        }
        // Starta tidtagning
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        // Bubble Sort
        for (int i = 0; i < numbers.Count - 1; i++)
        {
            for (int j = 0; j < numbers.Count - 1; j++)
            {
                if (numbers[j] > numbers[j + 1])
                {
                    int temp = numbers[j];
                    numbers[j] = numbers[j + 1];
                    numbers[j + 1] = temp;
                }
            }
        }

        // Stoppa tidtagning
        stopwatch.Stop();

        Console.WriteLine($"\nTid för sortering: {stopwatch.ElapsedMilliseconds} ms");
    }

    static void PrintList(List<int> list)
    {
        foreach (int number in list)
        {
            Console.Write(number + " ");
        }
        Console.WriteLine();
    }
} */

















/*using System;
using System.Collections.Generic;
using System.Diagnostics;

Stopwatch sw = new Stopwatch();

int number = 1000;

Random random = new Random();

List<int> numbers = new List<int>();

for (int i = 0; i < number; i++);

numbers.Add(random.Next(1,100)); */


