using SortLabNine.Models;
using SortLabNine.Services;
using SortLabNine.Sorting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SortLabNine.Views
{
    public partial class AnalysisWindow : Window
    {
        public AnalysisWindow()
        {
            InitializeComponent();

            LoadAnalysis();

        }
        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            AnalysisGrid.ItemsSource = null;
            AnalysisText.Text = "";
        }
        private void LoadAnalysis()
        {
            var methods = new ISortStrategy[]
            {
        new SelectionSort(), new RadixSort()
            };

            int[] sizes = { 10, 100, 150 };

            var results = new List<AnalysisResult>();

            foreach (var size in sizes)
            {
                var array = ArrayGenerator.Generate(size);

                foreach (var method in methods)
                {
                    var result = method.Sort(array);

                    results.Add(new AnalysisResult
                    {
                        Size = size,
                        Method = method.Name,
                        Comparisons = result.Comparisons,
                        Swaps = result.Swaps,
                        Time = result.Time
                    });
                }
            }
            

            AnalysisGrid.ItemsSource = results;
            var bestTime = results.GroupBy(r => r.Method).Select(g => new
            {
                Method = g.Key,
                TotalTime = g.Sum(x => x.Time)
            }).OrderBy(x => x.TotalTime).First();

            var worstOps = results.GroupBy(r => r.Method).Select(g => new
            {
                Method = g.Key,
                TotalOps = g.Sum(x => x.Comparisons + x.Swaps)
            }).OrderByDescending(x => x.TotalOps).First();
            AnalysisText.Text = $"{bestTime.Method} показал лучшее время.\n" +
                $"{worstOps.Method} выполняет больше операций.\n" +
                $"На малых массивах различия незначительны.";
        }
    }
}
