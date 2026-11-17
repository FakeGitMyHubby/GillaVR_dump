namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
public struct Unicode
{
	internal struct Comparison
	{
		public bool terminates; //Field offset: 0x0
		public int result; //Field offset: 0x4

		public Comparison(Rune runeA, ConversionError errorA, Rune runeB, ConversionError errorB) { }

	}

	public const int kMaximumValidCodePoint = null; //Field offset: 0x0

	public static Rune BadRune
	{
		 get { } //Length: 8
	}

	public static Rune ReplacementCharacter
	{
		 get { } //Length: 8
	}

	private static int CountRunes(byte* utf8Buffer, int utf8Length, int maxRunes = null) { }

	private static int FindUtf8CharStartInReverse(byte* ptr, ref int index) { }

	public static Rune get_BadRune() { }

	public static Rune get_ReplacementCharacter() { }

	private static bool IsLeadingSurrogate(char c) { }

	private static bool IsTrailingSurrogate(char c) { }

	public static bool IsValidCodePoint(int codepoint) { }

	public static bool NotTrailer(byte b) { }

	internal static ConversionError UcsToUcs(out Rune rune, Rune* buffer, ref int index, int capacity) { }

	public static ConversionError UcsToUtf16(char* buffer, ref int index, int capacity, Rune rune) { }

	public static ConversionError UcsToUtf8(byte* buffer, ref int index, int capacity, Rune rune) { }

	public static ConversionError Utf16ToUcs(out Rune rune, char* buffer, ref int index, int capacity) { }

	public static ConversionError Utf16ToUtf8(char* utf16Buffer, int utf16Length, byte* utf8Buffer, out int utf8Length, int utf8Capacity) { }

	public static ConversionError Utf8ToUcs(out Rune rune, byte* buffer, ref int index, int capacity) { }

	internal static ConversionError Utf8ToUcsReverse(out Rune rune, byte* buffer, ref int index, int capacity) { }

	public static ConversionError Utf8ToUtf16(byte* utf8Buffer, int utf8Length, char* utf16Buffer, out int utf16Length, int utf16Capacity) { }

	public static ConversionError Utf8ToUtf8(byte* srcBuffer, int srcLength, byte* destBuffer, out int destLength, int destCapacity) { }

}

