namespace Newtonsoft.Json.Utilities;

internal static class AsyncUtils
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <FromCanceled>b__5_0() { }

	}

	private sealed class <>c__3`2
	{
		public static readonly <>c__3<T, T> <>9; //Field offset: 0x0
		public static Action <>9__3_0; //Field offset: 0x0

		private static <>c__3`2() { }

		public <>c__3`2() { }

		internal void <EnsureDictionary>b__3_0() { }

	}

	public static readonly Task<bool> False; //Field offset: 0x0
	public static readonly Task<bool> True; //Field offset: 0x8
	internal static readonly Task CompletedTask; //Field offset: 0x10

	private static AsyncUtils() { }

	public static Task CancelIfRequestedAsync(CancellationToken cancellationToken) { }

	public static Task<TKey> CancelIfRequestedAsync(CancellationToken cancellationToken) { }

	public static Task FromCanceled(CancellationToken cancellationToken) { }

	public static Task<TValue> FromCanceled(CancellationToken cancellationToken) { }

	public static bool IsCompletedSuccessfully(Task task) { }

	public static Task<int> ReadAsync(TextReader reader, char[] buffer, int index, int count, CancellationToken cancellationToken) { }

	internal static Task<bool> ToAsync(bool value) { }

	public static Task WriteAsync(TextWriter writer, char value, CancellationToken cancellationToken) { }

	public static Task WriteAsync(TextWriter writer, string value, CancellationToken cancellationToken) { }

	public static Task WriteAsync(TextWriter writer, char[] value, int start, int count, CancellationToken cancellationToken) { }

}

