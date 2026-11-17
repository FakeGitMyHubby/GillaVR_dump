namespace System.Globalization;

public static class CharUnicodeInfo
{

	private static ReadOnlySpan<byte> CategoriesValue
	{
		 get { } //Length: 80
	}

	private static ReadOnlySpan<byte> CategoryLevel1Index
	{
		 get { } //Length: 80
	}

	private static ReadOnlySpan<byte> CategoryLevel2Index
	{
		 get { } //Length: 80
	}

	private static ReadOnlySpan<byte> CategoryLevel3Index
	{
		 get { } //Length: 80
	}

	private static ReadOnlySpan<byte> get_CategoriesValue() { }

	private static ReadOnlySpan<byte> get_CategoryLevel1Index() { }

	private static ReadOnlySpan<byte> get_CategoryLevel2Index() { }

	private static ReadOnlySpan<byte> get_CategoryLevel3Index() { }

	public static UnicodeCategory GetUnicodeCategory(char ch) { }

	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	public static UnicodeCategory GetUnicodeCategory(int codePoint) { }

	internal static int InternalConvertToUtf32(string s, int index) { }

	internal static int InternalConvertToUtf32(string s, int index, out int charLength) { }

	internal static byte InternalGetCategoryValue(int ch, int offset) { }

	internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index) { }

	internal static UnicodeCategory InternalGetUnicodeCategory(string str, int index, out int charLength) { }

	internal static bool IsCombiningCategory(UnicodeCategory uc) { }

	internal static bool IsWhiteSpace(string s, int index) { }

	internal static bool IsWhiteSpace(char c) { }

}

