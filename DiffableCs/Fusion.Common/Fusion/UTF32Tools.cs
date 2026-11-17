namespace Fusion;

public static class UTF32Tools
{
	public struct CharEnumerator : IEnumerator<TElement>, T, IEnumerator<TValue>
	{
		private int _index; //Field offset: 0x0
		private int _length; //Field offset: 0x4
		private char _pendingLowSurrogate; //Field offset: 0x8
		private uint* _ptr; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(0)]
		private char <Current>k__BackingField; //Field offset: 0x18

		public char Current
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 40
		}

		internal CharEnumerator(uint* utf32, int length) { }

		public void Dispose() { }

		[CompilerGenerated]
		[IsReadOnly]
		public char get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		[CompilerGenerated]
		private void set_Current(char value) { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct FastAbs
	{
		public const uint Mask = null; //Field offset: 0x0
		public uint UInt32; //Field offset: 0x0
		public float Single; //Field offset: 0x0

	}


	internal static int CompareOrdinal(ReadOnlySpan<uint> strA, ReadOnlySpan<uint> strB, bool ignoreCase) { }

	internal static int CompareOrdinal(string strA, ReadOnlySpan<uint> strB, bool ignoreCase = null) { }

	public static ConversionResult Convert(string str, uint* dst, int dstCapacity) { }

	public static ConversionResult Convert(char* str, int strLength, uint* dst, int dstCapacity) { }

	public static ConversionResult Convert(string str, Span<uint> dst) { }

	public static ConversionResult Convert(ReadOnlySpan<char> str, Span<uint> dst) { }

	internal static bool EndsWithOrdinal(ReadOnlySpan<uint> strA, ReadOnlySpan<uint> strB, bool ignoreCase = null) { }

	internal static bool EndsWithOrdinal(ReadOnlySpan<uint> strA, string strB, bool ignoreCase = null) { }

	internal static int GetHashDeterministic(ReadOnlySpan<uint> str) { }

	private static char GetHighSurrogate(uint scalar) { }

	public static int GetLength(string str) { }

	private static char GetLowSurrogate(uint scalar) { }

	internal static int IndexOf(ReadOnlySpan<uint> str, ReadOnlySpan<uint> pattern) { }

	internal static int IndexOf(ReadOnlySpan<uint> str, string pattern) { }

	private static bool IsValidCodePoint(uint scalar) { }

	private static uint ReadNextCodePoint(ref char* pstr, char* end) { }

	internal static bool StartsWithOrdinal(ReadOnlySpan<uint> strA, string strB, bool ignoreCase = null) { }

	internal static bool StartsWithOrdinal(ReadOnlySpan<uint> strA, ReadOnlySpan<uint> strB, bool ignoreCase = null) { }

	private static void Swap(ref int a, ref int b) { }

	internal static void ToLowerInvariant(ReadOnlySpan<uint> src, Span<uint> dst) { }

	private static uint ToLowerInvariant(uint value) { }

	internal static void ToUpperInvariant(ReadOnlySpan<uint> src, Span<uint> dst) { }

	private static uint ToUpperInvariant(uint value) { }

	private static ValueTuple<char, char> ToUTF16(uint scalar) { }

	private static uint ToUTF32(char charOrHighSurrogate, char lowSurrogate = null) { }

}

