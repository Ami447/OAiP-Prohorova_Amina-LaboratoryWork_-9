using SortLabNine.Models;
using SortLabNine.Services;
using System.Collections.Generic;
using System.Diagnostics;

namespace SortLabNine.Sorting
{

    public class SelectionSort : ISortStrategy
    {

        public string Name => "Метод выбора";

        public SortResult Sort(int[] array)
        {

            int[] arr = (int[])array.Clone();
            int comparisons = 0;
            int swaps = 0;

            var steps = new List<string>(); 

            var sw = Stopwatch.StartNew();

            for (int i = 0; i < arr.Length - 1; i++)
            {
                int min = i;

                for (int j = i + 1; j < arr.Length; j++)
                {
                    comparisons++;

                    
                    LogService.InputInfoAboutComparison(arr[min], arr[j]);


                    steps.Add(FormatArray(arr, min, j));

                    if (arr[j] < arr[min])
                        min = j;
                }

                if (min != i)
                {
                    swaps++;
                    steps.Add(string.Join(" ", arr));

                    LogService.InputInfoAboutPermutation(arr[i], arr[min]);

                    
                    int temp = arr[i];
                    arr[i] = arr[min];
                    arr[min] = temp;

                    
                    steps.Add(string.Join(" ", arr));
                }
            }

            sw.Stop();

            return new SortResult
            {
                SortedArray = arr,
                Comparisons = comparisons,
                Swaps = swaps,
                Time = sw.ElapsedMilliseconds,
                Steps = steps
            };
        }

        private string FormatArray(int[] arr, int i, int j)
        {
            string result = "";

            for (int k = 0; k < arr.Length; k++)
            {
                if (k == i || k == j)
                    result += "[" + arr[k] + "] ";
                else
                    result += arr[k] + " ";
            }

            return result;
        }

    }
}