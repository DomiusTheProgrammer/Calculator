using CommunityToolkit.Mvvm.ComponentModel;

namespace Calculator.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";
    public static void ClearScreen()
    {
        // Implement the logic to clear the screen here
    }
}
