using System;
using System.Globalization;
using System.Numerics;
using Avalonia.Controls;

namespace Calculator.Views;

public partial class MainWindow : Window
{
    // ? means the variable can be null
    private string _input = "0";
    private string _operator = "";
    private decimal? _leftValue;

    // Helper class to format character
    private string FormatDisplay(string input)
    {
        if (!decimal.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            return input;
        var absolute = Math.Abs(value);
        if (input.Length <= 15 && (absolute == 0 || absolute >= 0.000000001m))
            return input;
        return value.ToString("0.#########e+0", CultureInfo.InvariantCulture);
    }


    // Main window constructor
    public MainWindow()
    {
        InitializeComponent();
    }

    // Append a character to the input string
    public void Append(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var display = this.FindControl<TextBlock>("DisplayText");
        if (display is null || sender is not Button button) return;

        var key = button.Content?.ToString();
        if (string.IsNullOrEmpty(key)) return;

        if (key == "᛫")
        {
            key = ".";
        }
        if (key == "᛫")
        {

            if (!_input.Contains("᛫"))
                return;
            _input = string.IsNullOrEmpty(_input) ? "0." : _input + ".";
        }
        else
        {
            _input = _input == "0" ? key : _input + key;
        }
        display.Text = FormatDisplay(_input);
    }

    // Add the current input to the left value
    public void Add(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _leftValue = Decimal.Parse(_input);
        _operator = "+";
        _input = "";

        DisplayText.Text = "+";
    }

    // Subtract the current input from the left value
    public void Subtract(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _leftValue = Decimal.Parse(_input);
        _operator = "−";
        _input = "";

        DisplayText.Text = "−";
    }

    // Multiply the current input by the left value
    public void Multiply(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _leftValue = Decimal.Parse(_input);
        _operator = "×";
        _input = "";

        DisplayText.Text = "×";
    }

    // Divide the current input by the left value
    public void Divide(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _leftValue = Decimal.Parse(_input);
        _operator = "÷";
        _input = "";

        DisplayText.Text = "÷";
    }

    // Change the sign of the current input
    public void ChangeSign(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_input) || _input == "0") return;
        _input = _input.StartsWith("-") ? _input.Substring(1) : "-" + _input;
        DisplayText.Text = FormatDisplay(_input);
    }

    // Calculate the percentage of the current input
    public void CalculatePercentage(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_input)) return;
        var value = Decimal.Parse(_input);
        value /= 100;
        _input = value.ToString();
        DisplayText.Text = FormatDisplay(_input);
    }

    // Clear the current input and reset the display to 0
    public void ClearScreen(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        TextBlock? textBlock = this.FindControl<TextBlock>("DisplayText");
        if (textBlock is not null)
        {
            textBlock.Text = "0";
        }
        _input = "0";
    }

    // Delete the last character from the current input
    public void DeleteLastCharacter(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_input)) return;
        _input = _input.Length > 1 ? _input.Substring(0, _input.Length - 1) : "0";
        DisplayText.Text = FormatDisplay(_input);
    }

    // Calculate the result based on the current operator and input
    public void Calculate(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_leftValue is null || string.IsNullOrWhiteSpace(_input))
            return;

        var rightValue = Decimal.Parse(_input);

        var result = _operator switch
        {
            "+" => _leftValue.Value + rightValue,
            "−" => _leftValue.Value - rightValue,
            "×" => _leftValue.Value * rightValue,
            "÷" => rightValue == 0
                ? throw new DivideByZeroException()
                : _leftValue.Value / rightValue,
            _ => rightValue
        };

        _input = result.ToString();
        _leftValue = null;
        _operator = "";
        DisplayText.Text = FormatDisplay(_input);
        _operator = "";
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}