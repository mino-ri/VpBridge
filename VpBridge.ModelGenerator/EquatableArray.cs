using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace VpBridge.ModelGenerator;

[CollectionBuilder(typeof(EquatableArrayBuilder), "Create")]
public readonly struct EquatableArray<T>(ImmutableArray<T> array)
    : IEquatable<EquatableArray<T>>, IEnumerable<T>
    where T : IEquatable<T>
{
    public static readonly EquatableArray<T> Empty = new(ImmutableArray<T>.Empty);

    public EquatableArray(ReadOnlySpan<T> values) : this(ImmutableArray.Create(values)) { }

    private readonly ImmutableArray<T> _array = array;

    public ImmutableArray<T> Get() => _array;

    public int Length => _array.Length;

    public bool Equals(EquatableArray<T> other) => _array.AsSpan().SequenceEqual(other._array.AsSpan());
    public override bool Equals(object? obj) => obj is EquatableArray<T> other && Equals(other);
    public override int GetHashCode()
    {
        int hash = 0;
        foreach (var item in _array) hash = (hash, item).GetHashCode();
        return hash;
    }

    public ImmutableArray<T>.Enumerator GetEnumerator() => _array.GetEnumerator();

    IEnumerator<T> IEnumerable<T>.GetEnumerator() => ((IEnumerable<T>)_array).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)_array).GetEnumerator();
}

public static class EquatableArrayBuilder
{
    public static EquatableArray<T> Create<T>(ReadOnlySpan<T> values)
        where T : IEquatable<T>
        => new(values);
}
