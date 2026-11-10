using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge;

/// <summary>
/// Provides extension methods for <see cref="IBStream"/>.
/// </summary>
public static class ByteStreamExtensions
{
    /// <summary>
    /// Writes a block of bytes to the stream.
    /// </summary>
    /// <typeparam name="T">The type of the data block.</typeparam>
    /// <param name="stream">The stream for writing data.</param>
    /// <param name="span">The data block to be written to.</param>
    public static void WriteAll<T>(this IBStream stream, ReadOnlySpan<T> span)
        where T : struct
    {
        var bytes = MemoryMarshal.AsBytes(span);
        while (bytes.Length > 0)
        {
            var written = 0;
            stream.Write(bytes, new NullableRef<int>(ref written)).ThrowIfFailed();
            if (written <= 0) break;
            bytes = bytes[written..];
        }
    }

    /// <summary>
    /// Read all data from the stream.
    /// </summary>
    /// <typeparam name="T">The type of the data block.</typeparam>
    /// <param name="stream">The stream for reading data.</param>
    /// <param name="stackBuffer">The pre-allocated buffer. If the data read exceeds this size, a new array is allocated.</param>
    /// <returns>The data block that has been read.</returns>
    public static Span<T> ReadAll<T>(this IBStream stream, Span<T> stackBuffer)
        where T : struct
    {
        var tSize = Unsafe.SizeOf<T>();
        var length = stream.GetLength() / tSize;
        var span = length > stackBuffer.Length ? new T[length] : stackBuffer;
        var bytes = MemoryMarshal.AsBytes(span);
        var totalReadBytes = 0;
        while (totalReadBytes < bytes.Length)
        {
            var read = 0;
            stream.Read(bytes[totalReadBytes..], new(ref read)).ThrowIfFailed();
            if (read <= 0) break;
            totalReadBytes += read;
        }

        return span[..(totalReadBytes / tSize)];
    }

    /// <summary>
    /// Gets the number of bytes contained in the stream.
    /// </summary>
    /// <param name="stream">The target stream.</param>
    /// <returns>The number of bytes contained in the stream.</returns>
    public static int GetLength(this IBStream stream)
    {
        stream.Tell(out var currentPosition).ThrowIfFailed();
        long endPosition = 0;
        stream.Seek(0, StreamSeekMode.End, new(ref endPosition)).ThrowIfFailed();
        stream.Seek(currentPosition, StreamSeekMode.Set, default).ThrowIfFailed();

        return checked((int)(endPosition - currentPosition));
    }
}
