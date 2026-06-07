using MauiDebugDemo.ViewModels;

namespace MauiDebugDemo.Views;

// Leaky page moved to XAML + ViewModel (VM starts timer and never stops)
public partial class TimerLeakPage : ContentPage
{
    public TimerLeakPage()
    {
        InitializeComponent();
        BindingContext = new TimerLeakPageViewModel();
    }
}

// =========================================================
// ✅ FIX: Dừng timer đúng lifecycle (kept unchanged)
// =========================================================
public partial class TimerLeakPage : ContentPage, IDisposable
{
    private Timer? _timer;
    private int _tickCount = 0;
    private bool _disposed;

    // ✅ Khởi động timer khi page hiện ra
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _tickCount = 0;

        _timer = new Timer(
            OnTimerTick,
            null,
            TimeSpan.Zero,
            TimeSpan.FromSeconds(1)
        );

        TimerStatusLabel.Text = "✅ Timer đang chạy";
        System.Diagnostics.Debug.WriteLine("[FIX] Timer started");
    }

    // ✅ Dừng timer khi page ẩn đi
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        StopTimer();
        System.Diagnostics.Debug.WriteLine("[FIX] Timer stopped on Disappearing ✓");
    }

    private void StopTimer()
    {
        // Change(Infinite, Infinite) dừng timer ngay lập tức, không fire thêm
        _timer?.Change(Timeout.Infinite, Timeout.Infinite);
        _timer?.Dispose();
        _timer = null;
    }

    private void OnTimerTick(object? state)
    {
        _tickCount++;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            TickCountLabel.Text = $"Tick count: {_tickCount}";
            LastTickLabel.Text = $"Lần cuối: {DateTime.Now:HH:mm:ss}";
        });
    }

    private void OnStopTimerClicked(object sender, EventArgs e)
    {
        StopTimer();
        TimerStatusLabel.Text = "⏹ Timer đã dừng thủ công";
    }

    // ✅ IDisposable để cleanup nếu dùng với DI
    public void Dispose()
    {
        if (!_disposed)
        {
            StopTimer();
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}