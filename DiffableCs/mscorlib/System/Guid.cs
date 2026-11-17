namespace System;

[NonVersionable]
public struct Guid : TContainer, T, TContainer, T, TContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MatchNumberDelegate> <>9__98_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal MatchNumberDelegate <DoStrictParse>b__98_0() { }

	}

	private enum GuidParseThrowStyle : int
	{
		None = null,
		All = null,
		AllButOverflow = null,
	}

	[Flags]
	private enum GuidStyles : int
	{
		None = null,
		AllowParenthesis = null,
		AllowBraces = null,
		AllowDashes = null,
		AllowHexPrefix = null,
		RequireParenthesis = null,
		RequireBraces = null,
		RequireDashes = null,
		RequireHexPrefix = null,
		HexFormat = null,
		NumberFormat = null,
		DigitFormat = null,
		BraceFormat = null,
		ParenthesisFormat = null,
		Any = null,
	}

	private enum ParseFailureKind : int
	{
		None = null,
		ArgumentNull = null,
		Format = null,
		FormatWithParameter = null,
		NativeException = null,
		FormatWithInnerException = null,
	}

	public static readonly Guid Empty; //Field offset: 0x0
	private int _a; //Field offset: 0x0
	private short _b; //Field offset: 0x4
	private short _c; //Field offset: 0x6
	private byte _d; //Field offset: 0x8
	private byte _e; //Field offset: 0x9
	private byte _f; //Field offset: 0xA
	private byte _g; //Field offset: 0xB
	private byte _h; //Field offset: 0xC
	private byte _i; //Field offset: 0xD
	private byte _j; //Field offset: 0xE
	private byte _k; //Field offset: 0xF

	public Guid(byte[] b) { }

	public Guid(ReadOnlySpan<byte> b) { }

	public Guid(int a, short b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k) { }

	public Guid(string g) { }

	public int CompareTo(Guid value) { }

	public int CompareTo(object value) { }

	private static ReadOnlySpan<char> EatAllWhitespace(ReadOnlySpan<char> str) { }

	public override bool Equals(object o) { }

	public bool Equals(Guid g) { }

	public override int GetHashCode() { }

	private int GetResult(uint me, uint them) { }

	private static int HexsToChars(char* guidChars, int a, int b) { }

	private static int HexsToCharsHexOutput(char* guidChars, int a, int b) { }

	private static char HexToChar(int a) { }

	private static bool IsHexPrefix(ReadOnlySpan<char> str, int i) { }

	public static Guid NewGuid() { }

	public static bool op_Equality(Guid a, Guid b) { }

	public static bool op_Inequality(Guid a, Guid b) { }

	public static Guid Parse(ReadOnlySpan<char> input) { }

	public static Guid Parse(string input) { }

	private static bool StringToInt(ReadOnlySpan<char> str, int requiredLength, int flags, out int result, ref GuidResult parseResult) { }

	private static bool StringToInt(ReadOnlySpan<char> str, ref int parsePos, int requiredLength, int flags, out int result, ref GuidResult parseResult) { }

	private static bool StringToLong(ReadOnlySpan<char> str, ref int parsePos, int flags, out long result, ref GuidResult parseResult) { }

	private static bool StringToShort(ReadOnlySpan<char> str, int requiredLength, int flags, out short result, ref GuidResult parseResult) { }

	private static bool StringToShort(ReadOnlySpan<char> str, ref int parsePos, int requiredLength, int flags, out short result, ref GuidResult parseResult) { }

	private bool System.ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	public byte[] ToByteArray() { }

	public override string ToString() { }

	public string ToString(string format) { }

	public string ToString(string format, IFormatProvider provider) { }

	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null) { }

	public static bool TryParse(ReadOnlySpan<char> input, out Guid result) { }

	public static bool TryParse(string input, out Guid result) { }

	public static bool TryParseExact(ReadOnlySpan<char> input, ReadOnlySpan<char> format, out Guid result) { }

	public static bool TryParseExact(string input, string format, out Guid result) { }

	private static bool TryParseGuid(ReadOnlySpan<char> guidString, GuidStyles flags, ref GuidResult result) { }

	private static bool TryParseGuidWithDashes(ReadOnlySpan<char> guidString, ref GuidResult result) { }

	private static bool TryParseGuidWithHexPrefix(ReadOnlySpan<char> guidString, ref GuidResult result) { }

	private static bool TryParseGuidWithNoStyle(ReadOnlySpan<char> guidString, ref GuidResult result) { }

	private void WriteByteHelper(Span<byte> destination) { }

}

