using Microsoft.Win32;
using SortLabNine.Services;
using SortLabNine.Sorting;
using SortLabNine.Views;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace SortLabNine
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private ISortStrategy GetSelectedMethod()
        {
            var selected = (MethodList.SelectedItem as ListBoxItem)?.Content.ToString();
           
            if (selected == "Метод выбора")
                return new SelectionSort();

            if (selected == "Поразрядная")
                return new RadixSort();

            return null;
        }
        private void SizeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (SizeText != null)
                SizeText.Text = ((int)SizeSlider.Value).ToString();
        }

        
        private void LoadFromFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();

                if (dialog.ShowDialog() == true)
                {
                    string text = File.ReadAllText(dialog.FileName);

                    currentArray = text.Split(',', ';', ':', '.')
                                       .Select(x => int.Parse(x.Trim())).ToArray();

                    ArrayPanel.Children.Clear();
                    AddTextToPanel(string.Join(" ", currentArray));
                }

            }
            catch(Exception)
            {
                MessageBox.Show("Файл имеет неверный формат");
            }
        }
        private void SaveToFile_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();

            if (dialog.ShowDialog() == true)
            {
                string text =
                    "Итоговый массив:\n" + string.Join(" ", currentArray) +
                    "\n\nХод сортировки:\n" + LogService.content;

                File.WriteAllText(dialog.FileName, text);
            }
        }


        private void AddTextToPanel(string text)
        {
            var tb = new TextBlock
            {
                Text = text,
                Margin = new Thickness(5),
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap
            };

            ArrayPanel.Children.Add(tb);
        }
        private void Analysis_Click(object sender, RoutedEventArgs e)
        {
            var window = new AnalysisWindow();
            window.Show();
        }
        private int[] currentArray;



        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            int size = (int)SizeSlider.Value;
            currentArray = ArrayGenerator.Generate(size);

            ArrayPanel.Children.Clear(); 

            
            AddTextToPanel(string.Join(" ", currentArray));
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ArrayPanel.Children.Clear();
            ResultText.Text = "";
            currentArray = null;
        }

        private void Sort_Click(object sender, RoutedEventArgs e)
        {
            LogService.Clear();
            if (currentArray.Any(x => x < 0))
            {
                MessageBox.Show("Поразрядная сортировка не поддерживает отрицательные числа!",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var method = GetSelectedMethod();

            
            if (method == null || currentArray == null)
                return;

            var result = method.Sort(currentArray);

            ArrayPanel.Children.Clear(); 

            
            foreach (var step in result.Steps)
            {
                AddTextToPanel(step);
            }

            ResultText.Text =
                $"Сравнения: {result.Comparisons}\n" +
                $"Перестановки: {result.Swaps}\n" +
                $"Время: {result.Time} мс";
            currentArray = result.SortedArray;
        }

    }


}
