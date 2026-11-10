namespace VpBridge;

/// <summary>
/// Provides a base implementation of <see cref="IPluginBase"/> and <see cref="IConnectionPoint"/>
/// shared by audio processors and edit controllers.
/// </summary>
public abstract class AudioPluginBase : IPluginBase, IConnectionPoint
{
    private ComRef<IHostApplication>? _host = null;
    private ComRef<IConnectionPoint>? _peerConnection = null;

    /// <summary>
    /// Gets the host application context passed to <see cref="IPluginBase.Initialize(IHostApplication)"/>.
    /// Available only between initialization and termination.
    /// </summary>
    /// <exception cref="InvalidOperationException">This object is not initialized, or has been terminated.</exception>
    protected IHostApplication Host => _host?.Value ?? throw new InvalidOperationException("The object is not initialized.");

    /// <summary>
    /// Called when the host initializes this object.
    /// </summary>
    /// <param name="context">The host application context.</param>
    protected virtual void Initialize(IHostApplication context) { }

    /// <summary>
    /// Called when the host terminates this object, before the host context and the peer connection are released.
    /// </summary>
    protected virtual void Terminate() { }

    /// <summary>
    /// Sends a message to the connected peer.
    /// </summary>
    /// <param name="message">The message to send.</param>
    /// <returns><see langword="true"/> if the peer handled the message; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidOperationException">No peer is connected.</exception>
    protected bool SendMessage(IMessage message)
    {
        if (_peerConnection is null) throw new InvalidOperationException("The peer is null.");

        return _peerConnection.Value.Notify(message).ToBoolOrThrowIfFailed();
    }

    /// <summary>
    /// Called when a message is received from the connected peer.
    /// </summary>
    /// <param name="message">The received message.</param>
    /// <returns><see langword="true"/> if the message was handled; otherwise, <see langword="false"/>. The default implementation returns <see langword="false"/>.</returns>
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
        _host = null;
        _peerConnection?.Dispose();
        _peerConnection = null;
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
        if (!other.IsSameRef(_peerConnection?.Value)) return HResult.False;

        _peerConnection!.Dispose();
        _peerConnection = null;
        return HResult.True;
    }

    HResult IConnectionPoint.Notify(IMessage message)
    {
        return HResult.FromBool(OnReceiveMessage(message));
    }
}
