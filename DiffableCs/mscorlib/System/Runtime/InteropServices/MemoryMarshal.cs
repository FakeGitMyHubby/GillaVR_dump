namespace System.Runtime.InteropServices;

public static class MemoryMarshal
{

	public static Span<byte> AsBytes(Span<TResult> span) { }

	public static ReadOnlySpan<byte> AsBytes(ReadOnlySpan<T> span) { }

	public static Memory<T> AsMemory(ReadOnlyMemory<T> memory) { }

	public static Span<T> Cast(Span<T> span) { }

	public static ReadOnlySpan<TTo> Cast(ReadOnlySpan<TFrom> span) { }

	public static ReadOnlySpan<TTo> CreateReadOnlySpan(ref TTo reference, int length) { }

	public static Span<TFrom> CreateSpan(ref TFrom reference, int length) { }

	internal static T GetNonNullPinnableReference(Span<T> span) { }

	internal static T GetNonNullPinnableReference(ReadOnlySpan<T> span) { }

	public static T GetReference(Span<T> span) { }

	public static T GetReference(ReadOnlySpan<T> span) { }

	public static T Read(ReadOnlySpan<byte> source) { }

	public static bool TryGetArray(ReadOnlyMemory<T> memory, out ArraySegment<T> segment) { }

}

