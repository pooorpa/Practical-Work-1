using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void DetermineButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Text = "";
            ResultTextBlock.Text = "";

            if (!double.TryParse(SideATextBox.Text, out double a) || a <= 0 ||
                !double.TryParse(SideBTextBox.Text, out double b) || b <= 0 ||
                !double.TryParse(SideCTextBox.Text, out double c) || c <= 0)
            {
                ErrorTextBlock.Text = "Введите положительные числа для всех сторон";
                return;
            }

            if (a + b <= c || a + c <= b || b + c <= a)
            {
                ErrorTextBlock.Text = "Треугольник не существует\nСумма любых двух сторон должна быть больше третьей";
                return;
            }

            string triangleType = "Разносторонний";
            if (a == b && b == c)
                triangleType = "Равносторонний";
            else if (a == b || a == c || b == c)
                triangleType = "Равнобедренный";

            ResultTextBlock.Text = $"Тип треугольника: {triangleType}";
        }
    }
}