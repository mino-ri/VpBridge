using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge.Interop;

internal unsafe struct ManagedComHandle
{
    public IUnknownVtbl* Vtbl; // COM インターフェイスの要件を満たすため、必ず先頭に Vtbl を配置する
    public Guid Guid;
    public WeakGCHandle<ManagedComWrapper> ParentHandle;
}

/// <summary>
/// マネージドな COM オブジェクトをネイティブ向けに利用するラッパー。
/// </summary>
internal unsafe sealed class ManagedComWrapper
{
    private const int MaxInterfaceCount = 32;

    // 強い参照と参照カウント: AddRef で増加し、それが1以上である間は保持される
    private GCHandle<ManagedComWrapper> _thisHandle;

    // ネイティブ側の参照が無くなった場合でも即座に破棄せずにオブジェクトを残しておく場合 true
    private bool _leaveReference;
    // 弱い参照: オブジェクトが存在する限りは保持される
    private WeakGCHandle<ManagedComWrapper> _weakThisHandle;

    private ManagedComHandle* _interfaces;
    private int _interfacesCount;
    private SpinLock _lock;
    private uint _refCount;
    private Dictionary<(AllocateType, object), nint>? _allocatedMemories;

    internal enum AllocateType
    {
        Unicode,
        Utf8,
        Span,
    }

    public IUnknown Target { get; private set; }

    public ManagedComWrapper(IUnknown target)
    {
        if (target is NativeIUnknown) throw new ArgumentException("Native objects cannot be rewrapped for native Interop.", nameof(target));
        Target = target;
    }

    public HResult QueryInterface(Guid* guid, out ComPtr result)
    {
        bool lockTaken = false;
        try
        {
            _lock.Enter(ref lockTaken);

            if (_refCount == 0 && !_leaveReference)
            {
                result = default;
                return HResult.InternalError;
            }

            for (var i = 0; i < _interfacesCount; i++)
            {
                if (_interfaces[i].Guid == *guid)
                {
                    result = new ComPtr(&_interfaces[i]);
                    AddRefCore();
                    return HResult.Ok;
                }
            }

            if (_interfacesCount == MaxInterfaceCount)
            {
                result = default;
                return HResult.InternalError;
            }

            var vtbl = ComObjectMarshaller.QueryInterfaceManagedVtbl(Target, guid);
            if (vtbl == null)
            {
                result = default;
                return HResult.NoInterface;
            }

            var pResult = &_interfaces[_interfacesCount];
            pResult->Vtbl = vtbl;
            pResult->Guid = *guid;
            pResult->ParentHandle = _weakThisHandle;
            _interfacesCount++;

            result = new ComPtr(pResult);
            AddRefCore();
            return HResult.Ok;
        }
        finally
        {
            if (lockTaken) _lock.Exit();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AddRefCore()
    {
        if (_refCount == 0) _thisHandle = new(this);
        _refCount++;
    }

    public uint AddRef()
    {
        bool lockTaken = false;
        try
        {
            _lock.Enter(ref lockTaken);
            AddRefCore();
            return _refCount;
        }
        finally
        {
            if (lockTaken) _lock.Exit();
        }
    }

    public bool TryAddRef()
    {
        bool lockTaken = false;
        try
        {
            _lock.Enter(ref lockTaken);
            // オブジェクトが解放されると Target が null になるため、解放判定として使う
            if (Target is null) return false;

            if (_interfaces == null)
            {
                // 遅延初期化 (ComObjectMarshaller.ToNativeOut 内でコンストラクターのみを呼び出して使われない場合があるため)
                _weakThisHandle = new(this);
                _interfaces = (ManagedComHandle*)NativeMemory.Alloc((nuint)(sizeof(ManagedComHandle) * MaxInterfaceCount));
            }

            AddRefCore();
            return true;
        }
        finally
        {
            if (lockTaken) _lock.Exit();
        }
    }

    public uint Release()
    {
        bool lockTaken = false;
        try
        {
            _lock.Enter(ref lockTaken);
            if (_refCount > 0)
            {
                _refCount--;
                if (_refCount == 0)
                {
                    _thisHandle.Dispose();
                    if (!_leaveReference)
                    {
                        Dispose();
                    }
                }
            }
            return _refCount;
        }
        finally
        {
            if (lockTaken) _lock.Exit();
        }
    }

    public void RetainManaged()
    {
        _leaveReference = true;
        Release();
    }

    private void DisposeCore()
    {
        _thisHandle.Dispose();
        _weakThisHandle.Dispose();
        Target = default!;
        NativeMemory.Free(_interfaces);
        if (_allocatedMemories is not null)
        {
            foreach (var pair in _allocatedMemories)
            {
                NativeMemory.Free((void*)pair.Value);
            }
        }
    }

    private void Dispose()
    {
        ComObjectMarshaller.ReleaseManagedComWrapperCache(this);
        DisposeCore();
#pragma warning disable CA1816 // Dispose メソッドは、SuppressFinalize を呼び出す必要があります
        GC.SuppressFinalize(this);
#pragma warning restore CA1816 // Dispose メソッドは、SuppressFinalize を呼び出す必要があります
    }

    ~ManagedComWrapper()
    {
        DisposeCore();
    }

    public bool GetOrAllocateMemory(AllocateType allocateType, object key, nuint size, out nint pointer)
    {
        bool lockTaken = false;
        try
        {
            _lock.Enter(ref lockTaken);

            if (_allocatedMemories is { } && _allocatedMemories.TryGetValue((allocateType, key), out pointer))
            {
                return false;
            }

            pointer = (nint)NativeMemory.Alloc(size);
            _allocatedMemories ??= [];
            _allocatedMemories[(allocateType, key)] = pointer;
            return true;
        }
        finally
        {
            if (lockTaken) _lock.Exit();
        }
    }
}
