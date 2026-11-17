namespace System.Globalization;

internal class FormatProvider
{
	internal struct NumberBuffer
	{
		public int precision; //Field offset: 0x0
		public int scale; //Field offset: 0x4
		public bool sign; //Field offset: 0x8
		public char* overrideDigits; //Field offset: 0x10

		public char* digits
		{
			 get { } //Length: 8
		}

		public char* get_digits() { }

	}


	internal static void FormatBigInteger(ref ValueStringBuilder sb, int precision, int scale, bool sign, ReadOnlySpan<char> format, NumberFormatInfo numberFormatInfo, char[] digits, int startIndex) { }

	internal static bool TryStringToBigInteger(ReadOnlySpan<char> s, NumberStyles styles, NumberFormatInfo numberFormatInfo, StringBuilder receiver, out int precision, out int scale, out bool sign) { }

}

