using System;

namespace SortLabNine.Services
{
    public static class ArrayGenerator
    {
        public static int[] Generate(int size)
        {
            Random rand = new Random();
            int[] array = new int[size];

            for (int i = 0; i < size; i++)
                array[i] = rand.Next(0, 100);

            return array;
        }
    }
}