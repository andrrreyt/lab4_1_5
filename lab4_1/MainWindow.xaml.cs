using System;
using System.Text;
using System.Windows;

namespace ArrayDiagonalZero
{
    public partial class MainWindow : Window
    {
        private const int Size = 10; 

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ProcessArrayButton_Click(object sender, RoutedEventArgs e)
        {
            int[,] array = CreateAndFillArray();

            ProcessArrayDiagonal(array);

            DisplayArray(array);
        }

        private int[,] CreateAndFillArray()
        {
            int[,] array = new int[Size, Size];
            Random random = new Random();

            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    array[i, j] = random.Next(10, 100); 
                }
            }

            return array;
        }

        private void ProcessArrayDiagonal(int[,] array)
        {
            for (int i = 0; i < Size; i++)
            {
                array[i, Size - 1 - i] = 0; 
            }
        }

        private void DisplayArray(int[,] array)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    sb.Append($"{array[i, j],3}");
                }
                sb.AppendLine();
            }

            ArrayOutput.Text = sb.ToString();
        }
    }
}