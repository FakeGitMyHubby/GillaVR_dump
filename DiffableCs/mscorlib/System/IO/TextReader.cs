namespace System.IO;

public abstract class TextReader : MarshalByRefObject, T
{
	[CompilerGenerated]
	private struct <FlushAsyncInternal>d__74 : TKey
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public bool haveWrittenPreamble; //Field offset: 0x20
		public StreamWriter _this; //Field offset: 0x28
		public Encoding encoding; //Field offset: 0x30
		public Stream stream; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		public Encoder encoder; //Field offset: 0x48
		public char[] charBuffer; //Field offset: 0x50
		public int charPos; //Field offset: 0x58
		public byte[] byteBuffer; //Field offset: 0x60
		public bool flushEncoder; //Field offset: 0x68
		public bool flushStream; //Field offset: 0x69
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x70
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x80

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class NullTextReader : TextReader
	{

		public NullTextReader() { }

		public override int Read(char[] buffer, int index, int count) { }

		public override string ReadLine() { }

	}

	internal sealed class SyncTextReader : TextReader
	{
		internal readonly TextReader _in; //Field offset: 0x18

		internal SyncTextReader(TextReader t) { }

		public override void Close() { }

		protected override void Dispose(bool disposing) { }

		public override int Peek() { }

		public override int Read() { }

		public override int Read(char[] buffer, int index, int count) { }

		public override Task<int> ReadAsync(char[] buffer, int index, int count) { }

		public override string ReadLine() { }

		public override string ReadToEnd() { }

	}

	public static readonly TextReader Null; //Field offset: 0x0

	private static TextReader() { }

	protected TextReader() { }

	public virtual void Close() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual int Peek() { }

	public virtual int Read() { }

	public virtual int Read(char[] buffer, int index, int count) { }

	public virtual int Read(Span<char> buffer) { }

	public virtual Task<int> ReadAsync(char[] buffer, int index, int count) { }

	internal virtual ValueTask<int> ReadAsyncInternal(Memory<char> buffer, CancellationToken cancellationToken) { }

	public virtual string ReadLine() { }

	public virtual string ReadToEnd() { }

	public static TextReader Synchronized(TextReader reader) { }

}

