using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiDebugDemo.ViewModels;

public class ThreadCrashPageViewModel : INotifyPropertyChanged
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

    public ICommand BugDemoCommand { get; }
    public ICommand FixDemoCommand { get; }
    public ICommand FixWithDispatcherCommand { get; }

    public ThreadCrashPageViewModel()
    {
        BugDemoCommand = new Command(async () => await OnBugDemo());
        FixDemoCommand = new Command(async () => await OnFixDemo());
        FixWithDispatcherCommand = new Command(async () => await OnFixWithDispatcher());
    }

    private async Task OnBugDemo()
    {
        StatusText = "Đang chạy background task...";
        IsLoading = true;

        await Task.Run(() =>
        {
            Thread.Sleep(2000); // simulate heavy work

            // ❌ BUG: updating properties from background thread.
            // Raising PropertyChanged from background can cause UI thread exceptions.
            StatusText = "Xong! (sẽ crash trước khi đến đây)";
            IsLoading = false;
        });
    }

    private async Task OnFixDemo()
    {
        StatusText = "Đang chạy background task...";
        IsLoading = true;

        await Task.Run(() =>
        {
            Thread.Sleep(2000);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                StatusText = "✅ Xong! Không crash.";
                IsLoading = false;
            });
        });
    }

    private async Task OnFixWithDispatcher()
    {
        StatusText = "Đang chạy background task...";
        IsLoading = true;

        await Task.Run(() =>
        {
            Thread.Sleep(1000);

            // ✅ FIX ALTERNATIVE: use Dispatcher from Application (suitable in VM)
            Application.Current?.Dispatcher.Dispatch(() =>
            {
                StatusText = "✅ Fix bằng Dispatcher";
                IsLoading = false;
            });
        });
    }

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(backingStore, value)) return false;
        backingStore = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}