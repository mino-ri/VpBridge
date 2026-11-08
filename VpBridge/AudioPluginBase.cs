namespace VpBridge;

public abstract class AudioPluginBase : IPluginBase, IConnectionPoint
{
    private ComRef<IHostApplication> _host = null!;
    private ComRef<IConnectionPoint>? _peerConnection = null;
    protected IHostApplication Host => _host.Value;

    protected virtual void Initialize(IHostApplication context) { }

    protected virtual void Terminate() { }

    protected bool SendMessage(IMessage message)
    {
        if (_peerConnection is null) throw new InvalidOperationException("The peer is null.");

        return _peerConnection.Value.Notify(message).ToBoolOrThrowIfFaild();
    }

    protected virtual bool OnReceiveMessage(IMessage message) => false;

    HResult IPluginBase.Initialize(IHostApplication context)
    {
        _host = ComRef.Retain(context);

        Initialize(context);
        return HResult.Ok;
    }


    HResult IPluginBase.Terminate()
    {
        Terminate();
        _host?.Dispose();
        _peerConnection?.Dispose();
        return HResult.Ok;
    }

    HResult IConnectionPoint.Connect(IConnectionPoint other)
    {
        if (_peerConnection is { }) return HResult.False;

        _peerConnection = ComRef.Retain(other);
        return HResult.True;
    }

    HResult IConnectionPoint.Disconnect(IConnectionPoint other)
    {
        if (other.IsSameRef(_peerConnection?.Value)) return HResult.False;

        _peerConnection!.Dispose();
        _peerConnection = null;
        return HResult.True;
    }

    HResult IConnectionPoint.Notify(IMessage message)
    {
        return HResult.FromBool(OnReceiveMessage(message));
    }
}
