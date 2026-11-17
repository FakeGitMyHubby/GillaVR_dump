namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class Base64Encoder
{
	[CompilerGenerated]
	private sealed class <>c__6`1
	{
		[Nullable(0)]
		public static readonly <>c__6<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<T> <>9__6_0; //Field offset: 0x0

		private static <>c__6`1() { }

		public <>c__6`1() { }

		[NullableContext(0)]
		internal T <FromCanceled>b__6_0() { }

	}

	private const int Base64LineSize = null; //Field offset: 0x0
	private const int LineSizeInBytes = null; //Field offset: 0x0
	private readonly char[] _charsLine; //Field offset: 0x10
	private readonly TextWriter _writer; //Field offset: 0x18
	[Nullable(2)]
	private byte[] _leftOverBytes; //Field offset: 0x20
	private int _leftOverBytesCount; //Field offset: 0x28

	public Base64Encoder(TextWriter writer) { }

	public void Encode(byte[] buffer, int index, int count) { }

	[AsyncStateMachine(typeof(<EncodeAsync>d__13))]
	public Task EncodeAsync(byte[] buffer, int index, int count, CancellationToken cancellationToken) { }

	public void Flush() { }

	public Task FlushAsync(CancellationToken cancellationToken) { }

	private bool FulfillFromLeftover(byte[] buffer, int index, ref int count) { }

	private void StoreLeftOverBytes(byte[] buffer, int index, ref int count) { }

	private void ValidateEncode(byte[] buffer, int index, int count) { }

	private void WriteChars(char[] chars, int index, int count) { }

	private Task WriteCharsAsync(char[] chars, int index, int count, CancellationToken cancellationToken) { }

}

