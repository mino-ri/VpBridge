using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge;


/// <summary>
/// Represents a fixed-size array of variation names, one for each <see cref="Classification"/>.
/// Each element is a null-terminated UTF-8 string of up to 16 bytes.
/// Used by <see cref="IInfo.GetVariationsInfo(int, short, out ClassificationVariations)"/>.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[InlineArray(17)]
public partial struct ClassificationVariations
{
    private Byte16 _field;

    /// <summary>
    /// Enumerates the elements of <see cref="ClassificationVariations"/> as raw UTF-8 byte spans.
    /// </summary>
    /// <param name="parent">The <see cref="ClassificationVariations"/> to enumerate.</param>
    public ref struct Enumerator(in ClassificationVariations parent)
    {
        private readonly ref readonly ClassificationVariations _parent = ref parent;
        private int _index = -1;

        /// <summary>
        /// Gets the element at the current position of the enumerator.
        /// </summary>
        public readonly ReadOnlySpan<byte> Current => ((ReadOnlySpan<Byte16>)_parent)[_index];

        /// <summary>
        /// Advances the enumerator to the next element.
        /// </summary>
        /// <returns><see langword="true"/> if the enumerator was successfully advanced; <see langword="false"/> if the enumerator has passed the end.</returns>
        public bool MoveNext()
        {
            if (_index + 1 >= 17) return false;

            _index++;
            return true;
        }

        /// <summary>
        /// Sets the enumerator to its initial position, which is before the first element.
        /// </summary>
        public void Reset()
        {
            _index = -1;
        }
    }
}

/// <summary>
/// Provides extension members for <see cref="ClassificationVariations"/>.
/// </summary>
public static class ClassificationVariationsExtensions
{
    extension(ref ClassificationVariations cv)
    {
        /// <summary>
        /// Returns an enumerator that iterates through the elements.
        /// </summary>
        /// <returns>An enumerator for the elements.</returns>
        public ClassificationVariations.Enumerator GetEnumerator() => new(in cv);

        /// <summary>
        /// Gets the raw UTF-8 bytes of the element at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the element.</param>
        /// <returns>A writable span over the 16-byte element.</returns>
        public Span<byte> GetItem(int index) => ((Span<Byte16>)cv)[index];

        /// <summary>
        /// Gets the raw UTF-8 bytes of the element for the specified classification.
        /// </summary>
        /// <param name="classification">The classification whose element is returned.</param>
        /// <returns>A writable span over the 16-byte element.</returns>
        public Span<byte> GetItem(Classification classification) => ((Span<Byte16>)cv)[(int)classification];
    }
}
