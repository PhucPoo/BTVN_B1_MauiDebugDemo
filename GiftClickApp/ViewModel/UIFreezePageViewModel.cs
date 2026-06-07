using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiDebugDemo.ViewModels;

public class UIFreezePageViewModel : INotifyPropertyChanged
{
    private string _statusText = "Chờ...";
    private bool _isLoading;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand BugCommand { get; }
    public ICommand FixCommand { get; }

    public UIFreezePageViewModel()
    {
        BugCommand = new Command(OnBugDemo);
        FixCommand = new Command(async () => await OnFixDemo());
    }

    private void OnBugDemo()
    {
        // ❌ Runs heavy work on UI thread → UI freeze
        StatusText = "Đang xử lý... (UI đơ rồi!)";
        var result = HeavyComputation(5_000_000);
        StatusText = $"Kết quả: {result} (nhưng đã bị đơ {EstimatedFreezeMs(5_000_000)}ms)";
    }

    private async Task OnFixDemo()
    {
        // ✅ Run heavy work off UI thread
        IsLoading = true;
        StatusText = "Đang xử lý... (UI vẫn responsive!)";

        var result = await Task.Run(() => HeavyComputation(5_000_000));

        StatusText = $"✅ Kết quả: {result} — Không đơ!";
        IsLoading = false;
    }

    private static long HeavyComputation(int n)
    {
        long sum = 0;
        for (int i = 0; i < n; i++)
            sum += i;
        return sum;
    }

    private static string EstimatedFreezeMs(int n) =>
        n switch { >= 5_000_000 => "~500-2000", >= 1_000_000 => "~100-500", _ => "~50" };

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(backingStore, value)) return false;
        backingStore = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}