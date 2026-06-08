using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiDebugDemo.ViewModels;

public class TimerLeakPageViewModel : INotifyPropertyChanged
{
    private int _tickCount;
    private string _tickText = "Waiting...";
    private string _lastTickText = "";
    private System.Threading.Timer? _leakyTimer;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string TickText
    {
        get => _tickText;
        private set => SetProperty(ref _tickText, value);
    }

    public string LastTickText
    {
        get => _lastTickText;
        private set => SetProperty(ref _lastTickText, value);
    }

    // Lưu ý, Máy ảo này cố ý khởi động một bộ hẹn giờ và KHÔNG dừng nó
    // để tái tạo rò rỉ: System.Threading.Timer giữ một tham chiếu đến callback
    // điều này giữ cho VM này (và BindingContext của trang) luôn sống.
    public TimerLeakPageViewModel()
    {
        _tickCount = 0;
        _leakyTimer = new System.Threading.Timer(OnTimerTick, null, TimeSpan.Zero, TimeSpan.FromSeconds(1));
        System.Diagnostics.Debug.WriteLine("[LEAK VM] LeakyTimerPageViewModel created, timer started (won't be stopped)");
    }

    private void OnTimerTick(object? state)
    {
        _tickCount++;
        System.Diagnostics.Debug.WriteLine($"[LEAK VM] Tick #{_tickCount} — VM still alive");

        // Chuyển đến luồng giao diện người dùng để cập nhật các thuộc tính (để các ràng buộc được cập nhật an toàn)
        MainThread.BeginInvokeOnMainThread(() =>
        {
            TickText = $"Tick #{_tickCount}";
            LastTickText = $"Last: {DateTime.Now:HH:mm:ss}";
        });
    }

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(backingStore, value)) return false;
        backingStore = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

    ~TimerLeakPageViewModel()
    {
        System.Diagnostics.Debug.WriteLine("[LEAK VM] Finalizer called (unlikely because timer holds reference)");
    }
}