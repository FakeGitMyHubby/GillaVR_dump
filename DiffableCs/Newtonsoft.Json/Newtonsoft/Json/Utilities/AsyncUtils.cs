namespace Newtonsoft.Json.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class AsyncUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <FromCanceled>b__5_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__3`2
	{
		[Nullable(0)]
		public static readonly <>c__3<TKey, TValue> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__3_0; //Field offset: 0x0

		private static <>c__3`2() { }

		public <>c__3`2() { }

		internal void <EnsureDictionary>b__3_0() { }

	}

	public static readonly Task<bool> False; //Field offset: 0x0
	public static readonly Task<bool> True; //Field offset: 0x8
	internal static readonly Task CompletedTask; //Field offset: 0x10

	private static AsyncUtils() { }

	[Extension]
	[NullableContext(2)]
	public static Task CancelIfRequestedAsync(CancellationToken cancellationToken) { }

	[Extension]
	[NullableContext(2)]
	public static Task<T> CancelIfRequestedAsync(CancellationToken cancellationToken) { }

	[Extension]
	public static Task FromCanceled(CancellationToken cancellationToken) { }

	[Extension]
	public static Task<T> FromCanceled(CancellationToken cancellationToken) { }

	[Extension]
	public static bool IsCompletedSuccessfully(Task task) { }

	[Extension]
	public static Task<int> ReadAsync(TextReader reader, char[] buffer, int index, int count, CancellationToken cancellationToken) { }

	[Extension]
	internal static Task<bool> ToAsync(bool value) { }

	[Extension]
	public static Task WriteAsync(TextWriter writer, char value, CancellationToken cancellationToken) { }

	[Extension]
	public static Task WriteAsync(TextWriter writer, string value, CancellationToken cancellationToken) { }

	[Extension]
	public static Task WriteAsync(TextWriter writer, char[] value, int start, int count, CancellationToken cancellationToken) { }

}

