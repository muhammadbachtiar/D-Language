using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.BlazorUI.Services.State;
public class CartState
{
    private int _count;
    private readonly List<Func<Task>> _handlers = new();
    private readonly object _lock = new();

    public int Count
    {
        get { lock (_lock) { return _count; } }
        private set
        {
            bool changed;
            lock (_lock)
            {
                changed = _count != value;
                if (changed) _count = value;
            }
            if (changed) _ = NotifyChangedAsync();
        }
    }

    public void SetCount(int newCount) => Count = newCount;
    public void Increment() => SetCount(Count + 1);
    public void Decrement() => SetCount(Math.Max(0, Count - 1));

    public void Subscribe(Func<Task> handler)
    {
        if (handler == null) return;
        lock (_lock) { _handlers.Add(handler); }
    }

    public void Unsubscribe(Func<Task> handler)
    {
        if (handler == null) return;
        lock (_lock) { _handlers.Remove(handler); }
    }

    private async Task NotifyChangedAsync()
    {
        Func<Task>[] handlersCopy;
        lock (_lock) { handlersCopy = _handlers.ToArray(); }
        foreach (var h in handlersCopy)
        {
            try { await h(); }
            catch { /* log jika perlu */ }
        }
    }
}