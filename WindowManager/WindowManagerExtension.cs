using System.Runtime.InteropServices;
using Microsoft.CommandPalette.Extensions;

namespace WindowManager;

[Guid("1D3731D7-C76B-44C0-A279-B92853F2694C")]
public sealed partial class WindowManagerExtension : IExtension, IDisposable
{
    private readonly ManualResetEvent _disposed;
    private readonly WindowManagerCommandsProvider _provider = new();

    public WindowManagerExtension(ManualResetEvent disposed)
    {
        _disposed = disposed;
    }

    public object? GetProvider(ProviderType providerType) => providerType switch
    {
        ProviderType.Commands => _provider,
        _ => null,
    };

    public void Dispose() => _disposed.Set();
}
