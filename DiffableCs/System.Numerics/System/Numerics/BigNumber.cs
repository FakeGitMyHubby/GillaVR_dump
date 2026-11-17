namespace System.Numerics;

internal static class BigNumber
{
	[IsReadOnly]
	internal struct FastReducer
	{
		private readonly uint[] _modulus; //Field offset: 0x0
		private readonly uint[] _mu; //Field offset: 0x8
		private readonly uint[] _q1; //Field offset: 0x10
		private readonly uint[] _q2; //Field offset: 0x18
		private readonly int _muLength; //Field offset: 0x20

		public FastReducer(uint[] modulus) { }

		private static int DivMul(uint[] left, int leftLength, uint[] right, int rightLength, uint[] bits, int k) { }

		public int Reduce(uint[] value, int length) { }

		private static int SubMod(uint[] left, int leftLength, uint[] right, int rightLength, uint[] modulus, int k) { }

	}


	internal static string FormatBigInteger(BigInteger value, string format, NumberFormatInfo info) { }

	private static string FormatBigInteger(bool targetSpan, BigInteger value, string formatString, ReadOnlySpan<char> formatSpan, NumberFormatInfo info, Span<char> destination, out int charsWritten, out bool spanSuccess) { }

	private static string FormatBigIntegerToHex(bool targetSpan, BigInteger value, char format, int digits, NumberFormatInfo info, Span<char> destination, out int charsWritten, out bool spanSuccess) { }

	private static bool HexNumberToBigInteger(ref BigNumberBuffer number, ref BigInteger value) { }

	private static bool NumberToBigInteger(ref BigNumberBuffer number, ref BigInteger value) { }

	internal static BigInteger ParseBigInteger(string value, NumberStyles style, NumberFormatInfo info) { }

	internal static BigInteger ParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info) { }

	internal static char ParseFormatSpecifier(ReadOnlySpan<char> format, out int digits) { }

	internal static bool TryParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info, out BigInteger result) { }

	internal static bool TryValidateParseStyleInteger(NumberStyles style, out ArgumentException e) { }

}

