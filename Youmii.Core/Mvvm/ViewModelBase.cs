namespace Youmii.Core.Mvvm;



public abstract class ViewModelBase : ObservableObject, IDisposable
{
    private bool _disposed;

    
    
    public bool IsDisposed => _disposed;

    
    
    public void Dispose()
    {
        if (_disposed) return;

        Dispose(disposing: true);
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    
    
    protected virtual void Dispose(bool disposing)
    {
        
    }

    
    
    protected void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}
