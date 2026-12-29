using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;

namespace Calculator.Views;

public partial class MainWindow : Window
{
    // ? means the variable can be null
    private string _input = "0";
    private string _operator = "";
    private decimal? _leftValue;

    private bool _isOperatorPressed;

    // Helper class to format character
    private string FormatDisplay(string input)
    {
        if (!decimal.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            return input;
        var absolute = Math.Abs(value);
        if (input.Length <= 15 && (absolute == 0 || absolute >= 0.000000000000000000001m))
            return input;
        return value.ToString("0.###############e+0", CultureInfo.InvariantCulture);
    }

    // Main window constructor
    public MainWindow()
    {
        try
        {
            InitializeComponent();
            this.AddHandler(KeyDownEvent, OnKeyDown, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing MainWindow: {ex.Message}");
        }
    }

    // Append a character to the input string
    // 1. Wird vom Button-Click im XAML aufgerufen (Click="Append")
    public void Append(object? sender, Avalonia.Interactivity.RoutedEventArgs? e)
    {
        if (sender is not Button button) return;

        var key = button.Content?.ToString();
        if (!string.IsNullOrEmpty(key))
        {
            Append(key);
        }
    }

    // 2. Wird von Button-Click UND OnKeyDown aufgerufen
    public void Append(string key)
    {
        if (_isOperatorPressed)
        {
            _input = "";
            _isOperatorPressed = false;
        }
        var display = this.FindControl<TextBlock>("DisplayText");
        if (display is null || string.IsNullOrEmpty(key)) return;

        if (key == "᛫" || key == ",")
        {
            key = ".";
        }

        if (key == ".")
        {
            if (_input.Contains("."))
                return;
            _input = string.IsNullOrEmpty(_input) ? "0." : _input + ".";
        }
        else
        {
            _input = _input == "0" ? key : _input + key;
        }

        display.Text = FormatDisplay(_input);
        ShowOperationText(this, null); // 'sender' und 'e' existieren hier nicht, daher 'this, null'
    }

    // Parameter mit '?' versehen, damit 'null' aus OnKeyDown / Append erlaubt ist
    public void ShowOperationText(object? sender, Avalonia.Interactivity.RoutedEventArgs? e)
    {
        var result = _leftValue.HasValue
            ? $"{FormatDisplay(_leftValue.Value.ToString(CultureInfo.InvariantCulture))} {_operator}"
            : "";
        InputTextBox.Text = result;
    }

    public void OnKeyDown(object sender, KeyEventArgs e)
    {
        try
        {
            switch (e.Key)
            {
                case Key.Back:
                    DeleteLastCharacter(sender, null);
                    break;
                case Key.D1:
                case Key.NumPad1:
                    Append("1");
                    break;
                case Key.D2:
                case Key.NumPad2:
                    Append("2");
                    break;
                case Key.D3:
                case Key.NumPad3:
                    Append("3");
                    break;
                case Key.D4:
                case Key.NumPad4:
                    Append("4");
                    break;
                case Key.D5:
                case Key.NumPad5:
                    Append("5");
                    break;
                case Key.D6:
                case Key.NumPad6:
                    Append("6");
                    break;
                case Key.D7:
                case Key.NumPad7:
                    Append("7");
                    break;
                case Key.D8:
                case Key.NumPad8:
                    Append("8");
                    break;
                case Key.D9:
                case Key.NumPad9:
                    Append("9");
                    break;
                case Key.D0:
                case Key.NumPad0:
                    Append("0");
                    break;
                case Key.OemPeriod:
                case Key.Decimal:
                    Append(".");
                    break;
                case Key.Add:
                case Key.OemPlus:
                    Add(sender, e);
                    _isOperatorPressed = true;
                    break;
                case Key.Subtract:
                case Key.OemMinus:
                    Subtract(sender, e);
                    _isOperatorPressed = true;
                    break;
                case Key.Divide:
                case Key.D:
                    Divide(sender, e);
                    _isOperatorPressed = true;
                    break;
                case Key.Multiply:
                case Key.M: // Typically the '*' key on the main keyboard
                    Multiply(sender, e);
                    _isOperatorPressed = true;
                    break;
                case Key.C:
                case Key.Escape:
                    ClearScreen(sender, e);
                    break;
                case Key.S:
                    ChangeSign(sender, e);
                    break;
                case Key.P:
                    CalculatePercentage(sender, e);
                    _isOperatorPressed = true;
                    break;
                case Key.Enter:
                    Calculate(sender, e);
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling key down: {ex.Message}");
        }
    }

    // Add the current input to the left value
    public void Add(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isOperatorPressed) return;

        if (!decimal.TryParse(_input, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)) return;
        _leftValue = value;
        _operator = "+";
        _input = "";
        _isOperatorPressed = true;

        DisplayText.Text = "+";
        ShowOperationText(sender, e);
    }

    // Subtract the current input from the left value
    public void Subtract(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isOperatorPressed) return;

        if (!decimal.TryParse(_input, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)) return;
        _leftValue = value;
        _operator = "−";
        _input = "";
        _isOperatorPressed = true;

        DisplayText.Text = "−";
        ShowOperationText(sender, e);
    }

    // Multiply the current input by the left value
    public void Multiply(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isOperatorPressed) return;

        if (!decimal.TryParse(_input, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)) return;
        _leftValue = value;
        _operator = "×";
        _input = "";
        _isOperatorPressed = true;

        DisplayText.Text = "×";
        ShowOperationText(sender, e);
    }

    // Divide the current input by the left value
    public void Divide(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isOperatorPressed) return;

        if (!decimal.TryParse(_input, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)) return;
        _leftValue = value;
        _operator = "÷";
        _input = "";
        _isOperatorPressed = true;

        DisplayText.Text = "÷";
        ShowOperationText(sender, e);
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
        ShowOperationText(sender, e);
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

        try
        {
            // Important: Use InvariantCulture because you are using "." as the decimal separator
            var rightValue = decimal.Parse(_input, CultureInfo.InvariantCulture);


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


            // Manual check for underflow (in multiplication or division, the result becomes 0 even though no 0 was involved)
            if (result == 0m && (_operator == "×" || _operator == "÷") && _leftValue.Value != 0m && rightValue != 0m)
            {
                ShowError("Error: Underflow");
                return;
            }

            _input = result.ToString(CultureInfo.InvariantCulture);
            _leftValue = null;
            _operator = "";
            DisplayText.Text = FormatDisplay(_input);
            ShowOperationText(sender, e);
        }
        catch (OverflowException)
        {
            ShowError("Error: Overflow");
        }
        catch (DivideByZeroException)
        {
            ShowError("Error: Division by zero");
        }
    }

    // Helpmethod to show error and reset state
    private void ShowError(string message)
    {
        DisplayText.Text = message;
        InputTextBox.Text = "";
        _input = "0";
        _leftValue = null;
        _operator = "";
    }


}