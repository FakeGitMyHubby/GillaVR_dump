namespace System;

[Extension]
public static class MemoryExtensions
{

	[Extension]
	public static Span<T> AsSpan(T[] array) { }

	[Extension]
	public static ReadOnlySpan<char> AsSpan(string text, int start, int length) { }

	[Extension]
	public static ReadOnlySpan<char> AsSpan(string text, int start) { }

	[Extension]
	public static ReadOnlySpan<char> AsSpan(string text) { }

	[Extension]
	public static Span<T> AsSpan(T[] array, int start) { }

	[Extension]
	public static Span<T> AsSpan(T[] array, int start, int length) { }

	[Extension]
	public static bool Contains(ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType) { }

	[Extension]
	internal static bool Contains(ReadOnlySpan<char> source, char value) { }

	[Extension]
	public static void CopyTo(T[] source, Span<T> destination) { }

	[Extension]
	public static bool EndsWith(ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType) { }

	[Extension]
	public static bool EndsWith(ReadOnlySpan<T> span, ReadOnlySpan<T> value) { }

	[Extension]
	public static bool Equals(ReadOnlySpan<char> span, ReadOnlySpan<char> other, StringComparison comparisonType) { }

	[Extension]
	internal static bool EqualsOrdinal(ReadOnlySpan<char> span, ReadOnlySpan<char> value) { }

	[Extension]
	internal static bool EqualsOrdinalIgnoreCase(ReadOnlySpan<char> span, ReadOnlySpan<char> value) { }

	[Extension]
	public static int IndexOf(Span<T> span, ReadOnlySpan<T> value) { }

	[Extension]
	public static int IndexOf(ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType) { }

	[Extension]
	public static int IndexOf(ReadOnlySpan<T> span, T value) { }

	[Extension]
	public static int IndexOfAny(ReadOnlySpan<T> span, ReadOnlySpan<T> values) { }

	private static bool IsTypeComparableAsBytes(out ulong size) { }

	[Extension]
	public static int LastIndexOf(ReadOnlySpan<T> span, T value) { }

	[Extension]
	public static bool SequenceEqual(ReadOnlySpan<T> span, ReadOnlySpan<T> other) { }

	[Extension]
	public static bool SequenceEqual(Span<T> span, ReadOnlySpan<T> other) { }

	[Extension]
	public static bool StartsWith(ReadOnlySpan<T> span, ReadOnlySpan<T> value) { }

	[Extension]
	public static bool StartsWith(ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType) { }

	[Extension]
	public static int ToUpperInvariant(ReadOnlySpan<char> source, Span<char> destination) { }

	[Extension]
	public static ReadOnlySpan<char> Trim(ReadOnlySpan<char> span) { }

	[Extension]
	public static ReadOnlySpan<char> TrimEnd(ReadOnlySpan<char> span) { }

	[Extension]
	public static ReadOnlySpan<char> TrimStart(ReadOnlySpan<char> span) { }

}

