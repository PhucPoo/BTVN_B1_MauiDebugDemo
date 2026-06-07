namespace MauiDebugDemo.ViewModels;

// ViewModel / worker for RaceConditionPage.
// Contains the three demo implementations (unsafe, Interlocked, SemaphoreSlim).
public class RaceConditionPageViewModel
{
    // Biến dùng chung, không được bảo vệ
    private int _unsafeCounter = 0;

    // Biến được bảo vệ bằng Interlocked
    private int _safeCounter = 0;

    // SemaphoreSlim cho critical section phức tạp hơn
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
    private int _semaphoreCounter = 0;

    // =========================================================
    // ❌ BUG: Không đồng bộ → Race Condition
    // Kết quả thường < 1000 do mất update
    // =========================================================
    public async Task<string> RunUnsafeCounterAsync()
    {
        _unsafeCounter = 0;

        var tasks = Enumerable.Range(0, 5000)
            .Select(_ => Task.Run(() =>
            {
                // ❌ Đây là read-modify-write: KHÔNG ATOMIC!
                _unsafeCounter++;
            }));

        await Task.WhenAll(tasks);

        return $"❌ Counter = {_unsafeCounter} (kỳ vọng 5000, bị mất {5000 - _unsafeCounter})";
    }

    // =========================================================
    // ✅ FIX 1: Dùng Interlocked.Increment (Atomic)
    // =========================================================
    public async Task<string> RunInterlockedAsync()
    {
        _safeCounter = 0;

        var tasks = Enumerable.Range(0, 5000)
            .Select(_ => Task.Run(() =>
            {
                // ✅ Interlocked.Increment là atomic
                Interlocked.Increment(ref _safeCounter);
            }));

        await Task.WhenAll(tasks);

        return $"✅ Counter = {_safeCounter} (chính xác!)";
    }

    // =========================================================
    // ✅ FIX 2: Dùng SemaphoreSlim (cho async critical section)
    // =========================================================
    public async Task<string> RunSemaphoreAsync()
    {
        _semaphoreCounter = 0;

        var tasks = Enumerable.Range(0, 5000)
            .Select(_ => IncrementWithSemaphoreAsync());

        await Task.WhenAll(tasks);

        return $"✅ Counter = {_semaphoreCounter} (chính xác, hỗ trợ async!)";
    }

    private async Task IncrementWithSemaphoreAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            _semaphoreCounter++;
        }
        finally
        {
            _semaphore.Release();
        }
    }
}