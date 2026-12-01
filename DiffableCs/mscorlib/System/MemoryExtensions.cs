namespace System;

public static class MemoryExtensions
{

	public static Span<T> AsSpan(T[] array) { }

	public static ReadOnlySpan<char> AsSpan(string text, int start, int length) { }

	public static ReadOnlySpan<char> AsSpan(string text, int start) { }

	public static ReadOnlySpan<char> AsSpan(string text) { }

	public static Span<T> AsSpan(T[] array, int start) { }

	public static Span<T> AsSpan(T[] array, int start, int length) { }

	public static bool Contains(ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType) { }

	internal static bool Contains(ReadOnlySpan<char> source, char value) { }

	public static void CopyTo(T[] source, Span<T> destination) { }

	public static bool EndsWith(ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType) { }

	public static bool EndsWith(ReadOnlySpan<T> span, ReadOnlySpan<T> value) { }

	public static bool Equals(ReadOnlySpan<char> span, ReadOnlySpan<char> other, StringComparison comparisonType) { }

	internal static bool EqualsOrdinal(ReadOnlySpan<char> span, ReadOnlySpan<char> value) { }

	internal static bool EqualsOrdinalIgnoreCase(ReadOnlySpan<char> span, ReadOnlySpan<char> value) { }

	public static int IndexOf(Span<T> span, ReadOnlySpan<T> value) { }

	public static int IndexOf(ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType) { }

	public static int IndexOf(ReadOnlySpan<T> span, T value) { }

	public static int IndexOfAny(ReadOnlySpan<T> span, ReadOnlySpan<T> values) { }

	private static bool IsTypeComparableAsBytes(out ulong size) { }

	public static int LastIndexOf(ReadOnlySpan<T> span, T value) { }

	public static bool SequenceEqual(ReadOnlySpan<T> span, ReadOnlySpan<T> other) { }

	public static bool SequenceEqual(Span<T> span, ReadOnlySpan<T> other) { }

	public static bool StartsWith(ReadOnlySpan<T> span, ReadOnlySpan<T> value) { }

	public static bool StartsWith(ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType) { }

	public static int ToUpperInvariant(ReadOnlySpan<char> source, Span<char> destination) { }

	public static ReadOnlySpan<char> Trim(ReadOnlySpan<char> span) { }

	public static ReadOnlySpan<char> TrimEnd(ReadOnlySpan<char> span) { }

	public static ReadOnlySpan<char> TrimStart(ReadOnlySpan<char> span) { }

}

