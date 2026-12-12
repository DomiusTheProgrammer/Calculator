using Avalonia.Controls;

namespace Calculator.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public void ClearScreen(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        TextBox? textBox = this.FindControl<TextBox>("DisplayTextBox");
        if (textBox is not null)
        {
            textBox.Text = "0";
        }
    }
}