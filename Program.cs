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
            Console.WriteLine("=================================");
            Console.WriteLine($"Antal tal: {size}");

            List<int> original = CreateList(size);

            Console.WriteLine($"Bubble Sort:    {BubbleSort(new List<int>(original))} ms");
            Console.WriteLine($"Selection Sort: {SelectionSort(new List<int>(original))} ms");
            Console.WriteLine($"Merge Sort:     {MergeSortTime(new List<int>(original))} ms");
            Console.WriteLine($"Quick Sort:     {QuickSortTime(new List<int>(original))} ms");
        }
    }

    // ---------- Bubble Sort ----------
    static long BubbleSort(List<int> list)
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

    // ---------- Selection Sort ----------
    static long SelectionSort(List<int> list)
    {
        Stopwatch sw = Stopwatch.StartNew();

        for (int i = 0; i < list.Count - 1; i++)
        {
            int minIndex = i;

            for (int j = i + 1; j < list.Count; j++)
            {
                if (list[j] < list[minIndex])
                    minIndex = j;
            }

            int temp = list[i];
            list[i] = list[minIndex];
            list[minIndex] = temp;
        }

        sw.Stop();
        return sw.ElapsedMilliseconds;
    }

    // ---------- Merge Sort ----------
    static long MergeSortTime(List<int> list)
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
        int[] temp = new int[right - left + 1];
        int i = left, j = middle + 1, k = 0;

        while (i <= middle && j <= right)
        {
            if (list[i] < list[j])
                temp[k++] = list[i++];
            else
                temp[k++] = list[j++];
        }

        while (i <= middle)
            temp[k++] = list[i++];

        while (j <= right)
            temp[k++] = list[j++];

        for (int x = 0; x < temp.Length; x++)
            list[left + x] = temp[x];
    }

    // ---------- Quick Sort ----------
    static long QuickSortTime(List<int> list)
    {
        Stopwatch sw = Stopwatch.StartNew();
        QuickSort(list, 0, list.Count - 1);
        sw.Stop();
        return sw.ElapsedMilliseconds;
    }

    static void QuickSort(List<int> list, int low, int high)
    {
        if (low < high)
        {
            int pivotIndex = Partition(list, low, high);
            QuickSort(list, low, pivotIndex - 1);
            QuickSort(list, pivotIndex + 1, high);
        }
    }

    static int Partition(List<int> list, int low, int high)
    {
        int pivot = list[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (list[j] < pivot)
            {
                i++;
                int temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }

        int temp2 = list[i + 1];
        list[i + 1] = list[high];
        list[high] = temp2;

        return i + 1;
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
