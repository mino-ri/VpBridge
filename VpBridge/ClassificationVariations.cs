using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VpBridge;


[StructLayout(LayoutKind.Sequential)]
[InlineArray(17)]
public partial struct ClassificationVariations
{
    private Byte16 _field;

    public ref struct Enumerator(in ClassificationVariations parent)
    {
        private readonly ref readonly ClassificationVariations _parent = ref parent;
        private int _index = -1;

        public readonly ReadOnlySpan<byte> Current => ((ReadOnlySpan<Byte16>)_parent)[_index];

        public bool MoveNext()
        {
            if (_index > 17) return false;

            _index++;
            return true;
        }

        public void Reset()
        {
            _index = -1;
        }
    }
}

public static class ClassificationVariationsExtensions
{
    extension(ref ClassificationVariations cv)
    {
        public ClassificationVariations.Enumerator GetEnumerator() => new(in cv);

        public Span<byte> GetItem(int index) => ((Span<Byte16>)cv)[index];

        public Span<byte> GetItem(Classification classification) => ((Span<Byte16>)cv)[(int)classification];
    }
}
