namespace MauiDebugDemo.Services;

/// <summary>
/// Singleton service tồn tại suốt vòng đời app.
/// Được dùng để demo Memory Leak khi subscriber không unsubscribe.
/// </summary>
public class AppStateService
{
    // =========================================================
    // SINGLETON: Sống mãi → bất cứ thứ gì nó reference đến
    // sẽ không bao giờ bị GC thu hồi
    // =========================================================
    public static AppStateService Instance { get; } = new AppStateService();

    private AppStateService() { }

    // ❌ Event thông thường: giữ STRONG reference đến subscriber
    public event EventHandler? DataChanged;

    // ✅ WeakEventManager: giữ WEAK reference → cho phép GC thu hồi
    private readonly WeakEventManager _weakEventManager = new WeakEventManager();

    public event EventHandler SafeDataChanged
    {
        add => _weakEventManager.AddEventHandler(value);
        remove => _weakEventManager.RemoveEventHandler(value);
    }

    public int Counter { get; private set; } = 0;
    public int SubscriberCount => DataChanged?.GetInvocationList().Length ?? 0;

    public void TriggerDataChange()
    {
        Counter++;
        DataChanged?.Invoke(this, EventArgs.Empty);
        _weakEventManager.HandleEvent(this, EventArgs.Empty, nameof(SafeDataChanged));
    }

    public void Reset()
    {
        Counter = 0;
        // Force clean up invocation list (demo)
        DataChanged = null;
    }
}
