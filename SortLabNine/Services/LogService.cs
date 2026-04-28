using System;

namespace SortLabNine.Services
{
    public static class LogService
    {
        public static string content = "";

        public static string InputInfoAboutComparison(int first, int second)
        {
            string text = $"Сравниваем {first} и {second}\n";
            content += text;
            return text;
        }

        public static string InputInfoAboutPermutation(int first, int second)
        {
            string text = $"Перестановка {first} и {second}\n";
            content += text;
            return text;
        }

        public static void Clear()
        {
            content = "";
        }
    }
}