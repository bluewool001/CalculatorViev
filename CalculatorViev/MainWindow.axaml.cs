using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace CalculatorViev
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Epstein(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Buttons.IsVisible = false;
            Texts.Text = "Здравствуйте!";
        }
    }
}