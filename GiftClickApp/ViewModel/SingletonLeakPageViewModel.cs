using MauiDebugDemo.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiDebugDemo.ViewModels;

// Page ViewModel (exposes text + Commands)
public class SingletonLeakPageViewModel : INotifyPropertyChanged
{
    private string _leakyCountText = "Subscribers: 0";
    private string _fixedStatusText = "Chưa tạo VM";
    private FixedSingletonViewModel? _currentVm;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string LeakyCountText
    {
        get => _leakyCountText;
        set => SetProperty(ref _leakyCountText, value);
    }

    public string FixedStatusText
    {
        get => _fixedStatusText;
        set => SetProperty(ref _fixedStatusText, value);
    }

    public ICommand CreateLeakyVmCommand { get; }
    public ICommand CreateFixedVmCommand { get; }
    public ICommand TriggerEventCommand { get; }

    public SingletonLeakPageViewModel()
    {
        CreateLeakyVmCommand = new Command(OnCreateLeakyVm);
        CreateFixedVmCommand = new Command(OnCreateFixedVm);
        TriggerEventCommand = new Command(OnTriggerEvent);
    }

    private void OnCreateLeakyVm()
    {
        _ = new LeakySingletonViewModel();
        LeakyCountText = $"Subscribers: {AppStateService.Instance.SubscriberCount}";
        GC.Collect();
        LeakyCountText += " (GC không thể dọn!)";
    }

    private void OnCreateFixedVm()
    {
        _currentVm?.Dispose();
        _currentVm = new FixedSingletonViewModel();
        FixedStatusText = _currentVm.Status;
    }

    private void OnTriggerEvent()
    {
        AppStateService.Instance.TriggerDataChange();
        FixedStatusText = _currentVm?.Status ?? "Chưa tạo VM";
    }

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(backingStore, value)) return false;
        backingStore = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}

// =========================================================
// ❌ BUG ViewModel: Subscribe event của Singleton,
// không unsubscribe → Singleton giữ strong reference
// → ViewModel không bao giờ được GC
// =========================================================
public class LeakySingletonViewModel
{
    private static int _vmCount = 0;
    private readonly int _id;

    public string Status { get; private set; } = "";

    public LeakySingletonViewModel()
    {
        _id = ++_vmCount;
        AppStateService.Instance.DataChanged += OnDataChanged;
        Status = $"ViewModel #{_id} created";
        System.Diagnostics.Debug.WriteLine($"[SINGLETON LEAK] ViewModel #{_id} created");
    }

    private void OnDataChanged(object? sender, EventArgs e)
    {
        Status = $"ViewModel #{_id}: event #{AppStateService.Instance.Counter}";
        System.Diagnostics.Debug.WriteLine($"[SINGLETON LEAK] ViewModel #{_id} STILL ALIVE!");
    }

    ~LeakySingletonViewModel()
    {
        System.Diagnostics.Debug.WriteLine($"[SINGLETON LEAK] ViewModel #{_id} finalized (HIẾM KHI XẢY RA!)");
    }
}

// =========================================================
// ✅ FIX ViewModel 1: Implement IDisposable + Unsubscribe
// =========================================================
public class FixedSingletonViewModel : IDisposable
{
    private static int _fixedVmCount = 0;
    private readonly int _id;
    private bool _disposed;

    public string Status { get; private set; } = "";

    public FixedSingletonViewModel()
    {
        _id = ++_fixedVmCount;
        AppStateService.Instance.DataChanged += OnDataChanged;
        Status = $"Fixed ViewModel #{_id} subscribed";
        System.Diagnostics.Debug.WriteLine($"[FIX] FixedViewModel #{_id} created");
    }

    private void OnDataChanged(object? sender, EventArgs e)
    {
        Status = $"Fixed ViewModel #{_id}: nhận event #{AppStateService.Instance.Counter}";
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            AppStateService.Instance.DataChanged -= OnDataChanged;
            _disposed = true;
            System.Diagnostics.Debug.WriteLine($"[FIX] FixedViewModel #{_id} unsubscribed & disposed ✓");
        }
        GC.SuppressFinalize(this);
    }

    ~FixedSingletonViewModel()
    {
        System.Diagnostics.Debug.WriteLine($"[FIX] FixedViewModel #{_id} GC collected ✓");
    }
}

// =========================================================
// ✅ FIX ViewModel 2: Dùng SafeDataChanged (WeakEventManager)
// Không cần unsubscribe thủ công!
// =========================================================
public class WeakRefSingletonViewModel
{
    private static int _weakVmCount = 0;
    private readonly int _id;

    public string Status { get; private set; } = "";

    public WeakRefSingletonViewModel()
    {
        _id = ++_weakVmCount;
        AppStateService.Instance.SafeDataChanged += OnDataChanged;
        Status = $"WeakRef ViewModel #{_id} created";
    }

    private void OnDataChanged(object? sender, EventArgs e)
    {
        Status = $"WeakRef ViewModel #{_id}: event received";
    }

    ~WeakRefSingletonViewModel()
    {
        System.Diagnostics.Debug.WriteLine($"[WEAK] ViewModel #{_id} GC collected ✓");
    }
}