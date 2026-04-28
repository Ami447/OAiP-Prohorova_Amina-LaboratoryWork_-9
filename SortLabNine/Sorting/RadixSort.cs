using SortLabNine.Models;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace SortLabNine.Sorting
{
    public class RadixSort : ISortStrategy
    {
        public string Name => "Поразрядная сортировка";

        public SortResult Sort(int[] array)
        {
            int[] arr = (int[])array.Clone();
            int swaps = 0;
            var steps = new List<string>();

            var sw = Stopwatch.StartNew();

            int max = arr.Max();
            steps.Add("Исходный массив:");
            steps.Add(string.Join(" ", arr));
            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                
                CountingSort(arr, exp, ref swaps);
                if (exp == 10)
                {
                    
                    steps.Add("Десятки:");
                    steps.Add(FormatByDigit(arr, exp));

                    steps.Add("После:");
                    steps.Add(string.Join(" ", arr));
                }
            }

            sw.Stop();

            return new SortResult
            {
                SortedArray = arr,
                Comparisons = 0,
                Swaps = swaps,
                Time = sw.ElapsedMilliseconds,
                Steps = steps
            };
        }
        private string FormatByDigit(int[] arr, int exp)
        {
            var groups = new Dictionary<int, List<int>>();

            foreach (var num in arr)
            {
                int digit = (num / exp) % 10;

                if (!groups.ContainsKey(digit))
                    groups[digit] = new List<int>();

                groups[digit].Add(num);
            }

            var result = new List<string>();

            foreach (var g in groups.OrderBy(x => x.Key))
            {
                result.Add($"{g.Key}: {string.Join(",", g.Value)}");
            }

            return string.Join(" | ", result);
        }

        private void CountingSort(int[] arr, int exp, ref int swaps)
        {
            int[] output = new int[arr.Length];
            int[] count = new int[10];

            foreach (var num in arr)
                count[(num / exp) % 10]++;

            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = arr.Length - 1; i >= 0; i--)
            {
                output[count[(arr[i] / exp) % 10] - 1] = arr[i];
                count[(arr[i] / exp) % 10]--;
                swaps++;
            }

            System.Array.Copy(output, arr, arr.Length);
        }
    }
}