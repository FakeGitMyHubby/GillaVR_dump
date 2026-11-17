namespace System;

[Extension]
internal static class SpanHelpers
{

	public static void ClearWithoutReferences(ref byte b, ulong byteLength) { }

	public static void ClearWithReferences(ref nint ip, ulong pointerSizeLength) { }

	public static bool EndsWithCultureHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo) { }

	public static bool EndsWithCultureIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo) { }

	public static bool EndsWithOrdinalIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value) { }

	public static int IndexOf(ref T searchSpace, int searchSpaceLength, ref T value, int valueLength) { }

	public static int IndexOf(ref T searchSpace, T value, int length) { }

	public static int IndexOf(ref byte searchSpace, int searchSpaceLength, ref byte value, int valueLength) { }

	public static int IndexOf(ref byte searchSpace, byte value, int length) { }

	public static int IndexOf(ref char searchSpace, char value, int length) { }

	public static int IndexOfAny(ref byte searchSpace, int searchSpaceLength, ref byte value, int valueLength) { }

	public static int IndexOfAny(ref T searchSpace, int searchSpaceLength, ref T value, int valueLength) { }

	public static int IndexOfCultureHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo) { }

	public static int IndexOfCultureIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo) { }

	public static int IndexOfOrdinalHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, bool ignoreCase) { }

	public static int LastIndexOf(ref T searchSpace, T value, int length) { }

	public static int LastIndexOf(ref byte searchSpace, byte value, int length) { }

	public static int LastIndexOf(ref char searchSpace, char value, int length) { }

	private static int LocateFirstFoundChar(ulong match) { }

	private static int LocateFirstFoundChar(Vector<ushort> match) { }

	private static int LocateLastFoundChar(ulong match) { }

	private static int LocateLastFoundChar(Vector<ushort> match) { }

	public static int SequenceCompareTo(ref char first, int firstLength, ref char second, int secondLength) { }

	public static bool SequenceEqual(ref byte first, ref byte second, ulong length) { }

	public static bool SequenceEqual(ref T first, ref T second, int length) { }

	public static bool StartsWithCultureHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo) { }

	public static bool StartsWithCultureIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo) { }

	public static bool StartsWithOrdinalIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value) { }

}

