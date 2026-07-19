namespace BreakMate.App;

/// <summary>
/// Enforces a single running instance using a named <see cref="Mutex"/>. A second instance
/// signals the first (via a named <see cref="EventWaitHandle"/>) to surface its settings window,
/// then exits. The first instance listens for that signal and raises <see cref="Signaled"/>.
/// </summary>
internal sealed class SingleInstanceGuard : IDisposable
{
    // Session-local names: a per-user tray app only needs one instance per interactive session,
    // and Local scope avoids the extra privileges Global\ objects require.
    private const string MutexName = @"Local\BreakMate.SingleInstance.Mutex";
    private const string EventName = @"Local\BreakMate.SingleInstance.Event";

    private readonly Mutex _mutex;
    private readonly EventWaitHandle _signal;
    private RegisteredWaitHandle? _registration;
    private bool _disposed;

    private SingleInstanceGuard(Mutex mutex, bool isOwner, EventWaitHandle signal)
    {
        _mutex = mutex;
        IsFirstInstance = isOwner;
        _signal = signal;
    }

    /// <summary>Raised on a background thread when another instance asks this one to surface.</summary>
    public event Action? Signaled;

    public bool IsFirstInstance { get; }

    /// <summary>Attempts to acquire the single-instance mutex for this process.</summary>
    public static SingleInstanceGuard Acquire()
    {
        var mutex = new Mutex(initiallyOwned: true, MutexName, out var createdNew);
        var signal = new EventWaitHandle(false, EventResetMode.AutoReset, EventName);
        return new SingleInstanceGuard(mutex, createdNew, signal);
    }

    /// <summary>Starts listening for signals from later instances. Call only on the first instance.</summary>
    public void StartListening()
    {
        _registration = ThreadPool.RegisterWaitForSingleObject(
            _signal,
            (_, _) => Signaled?.Invoke(),
            state: null,
            millisecondsTimeOutInterval: Timeout.Infinite,
            executeOnlyOnce: false);
    }

    /// <summary>Signals the already-running instance to surface its window.</summary>
    public void SignalExistingInstance() => _signal.Set();

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _registration?.Unregister(null);
        if (IsFirstInstance)
        {
            _mutex.ReleaseMutex();
        }

        _mutex.Dispose();
        _signal.Dispose();
    }
}
