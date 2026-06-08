using MauiDebugDemo.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiDebugDemo.ViewModels;

public class EventLeakPageViewModel : INotifyPropertyChanged
{
    private string _leakyCountText = "Subscribers: 0";
    private string _fixedStatusText = "No fixed subscriber";
    private FixedEventSubscriber? _currentFixed;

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

    public ICommand CreateLeakySubscriberCommand { get; }
    public ICommand CreateFixedSubscriberCommand { get; }
    public ICommand TriggerEventCommand { get; }

    public EventLeakPageViewModel()
    {
        CreateLeakySubscriberCommand = new Command(OnCreateLeakySubscriber);
        CreateFixedSubscriberCommand = new Command(OnCreateFixedSubscriber);
        TriggerEventCommand = new Command(OnTriggerEvent);
    }

    private void OnCreateLeakySubscriber()
    {
        // Đăng ký một đối tượng LeakyEventSubscriber mới mà không hủy đăng ký, dẫn đến rò rỉ bộ nhớ    
        _ = new LeakyEventSubscriber();
        LeakyCountText = $"Subscribers: {AppStateService.Instance.SubscriberCount}";
        GC.Collect();
        LeakyCountText += " (GC likely cannot collect)";
    }

    private void OnCreateFixedSubscriber()
    {
        _currentFixed?.Dispose();
        _currentFixed = new FixedEventSubscriber();
        FixedStatusText = _currentFixed.Status;
    }

    private void OnTriggerEvent()
    {
        AppStateService.Instance.TriggerDataChange();
        FixedStatusText = _currentFixed?.Status ?? "No fixed subscriber";
    }

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(backingStore, value)) return false;
        backingStore = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}

// Người đăng ký sự kiện rò rỉ: không hủy đăng ký, dẫn đến rò rỉ bộ nhớ
public class LeakyEventSubscriber
{
    private static int _count = 0;
    private readonly int _id;
    public string Status { get; private set; } = "";

    public LeakyEventSubscriber()
    {
        _id = ++_count;
        AppStateService.Instance.DataChanged += OnDataChanged;
        Status = $"LeakySubscriber #{_id} created";
        System.Diagnostics.Debug.WriteLine($"[EVENT LEAK] Subscriber #{_id} created");
        // Note: no unsubscribe -> leak
    }

    private void OnDataChanged(object? sender, EventArgs e)
    {
        Status = $"LeakySubscriber #{_id} event #{AppStateService.Instance.Counter}";
        System.Diagnostics.Debug.WriteLine($"[EVENT LEAK] Subscriber #{_id} still alive");
    }

    ~LeakyEventSubscriber()
    {
        System.Diagnostics.Debug.WriteLine($"[EVENT LEAK] Subscriber #{_id} finalized (unlikely)");
    }
}

// Người đăng ký sự kiện cố định: hủy đăng ký trong Dispose, cho phép thu gom rác đúng cách
public class FixedEventSubscriber : IDisposable
{
    private static int _count = 0;
    private readonly int _id;
    private bool _disposed;
    public string Status { get; private set; } = "";

    public FixedEventSubscriber()
    {
        _id = ++_count;
        AppStateService.Instance.DataChanged += OnDataChanged;
        Status = $"FixedSubscriber #{_id} subscribed";
        System.Diagnostics.Debug.WriteLine($"[EVENT FIX] FixedSubscriber #{_id} created");
    }

    private void OnDataChanged(object? sender, EventArgs e)
    {
        Status = $"FixedSubscriber #{_id} received event #{AppStateService.Instance.Counter}";
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            AppStateService.Instance.DataChanged -= OnDataChanged;
            _disposed = true;
            System.Diagnostics.Debug.WriteLine($"[EVENT FIX] FixedSubscriber #{_id} unsubscribed & disposed");
        }
        GC.SuppressFinalize(this);
    }

    ~FixedEventSubscriber()
    {
        System.Diagnostics.Debug.WriteLine($"[EVENT FIX] FixedSubscriber #{_id} finalized");
    }
}