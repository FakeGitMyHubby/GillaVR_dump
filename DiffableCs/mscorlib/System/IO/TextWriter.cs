namespace System.IO;

public abstract class TextWriter : MarshalByRefObject, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<object, int> <>9__17_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <ReadAsyncInternal>b__17_0(object state) { }

	}

	private sealed class NullTextWriter : TextWriter
	{

		public override Encoding Encoding
		{
			 get { } //Length: 8
		}

		internal NullTextWriter() { }

		public override Encoding get_Encoding() { }

		public override void Write(char[] buffer, int index, int count) { }

		public override void Write(string value) { }

		public override void Write(char value) { }

		public override void WriteLine() { }

		public override void WriteLine(string value) { }

	}

	internal sealed class SyncTextWriter : TextWriter, TKey
	{
		private readonly TextWriter _out; //Field offset: 0x30

		public override Encoding Encoding
		{
			 get { } //Length: 28
		}

		public override IFormatProvider FormatProvider
		{
			 get { } //Length: 28
		}

		public override string NewLine
		{
			 get { } //Length: 28
		}

		internal SyncTextWriter(TextWriter t) { }

		public override void Close() { }

		protected override void Dispose(bool disposing) { }

		public override void Flush() { }

		public override Task FlushAsync() { }

		public override Encoding get_Encoding() { }

		public override IFormatProvider get_FormatProvider() { }

		public override string get_NewLine() { }

		public override void Write(char value) { }

		public override void Write(char[] buffer) { }

		public override void Write(string value) { }

		public override void Write(string format, object arg0, object arg1, object arg2) { }

		public override void Write(char[] buffer, int index, int count) { }

		public override Task WriteAsync(char[] buffer, int index, int count) { }

		public override Task WriteAsync(char value) { }

		public override Task WriteAsync(string value) { }

		public override void WriteLine() { }

		public override void WriteLine(string value) { }

		public override void WriteLine(string format, object arg0) { }

		public override void WriteLine(string format, object arg0, object arg1, object arg2) { }

	}

	public static readonly TextWriter Null; //Field offset: 0x0
	private static readonly char[] s_coreNewLine; //Field offset: 0x8
	protected char[] CoreNewLine; //Field offset: 0x18
	private string CoreNewLineStr; //Field offset: 0x20
	private IFormatProvider _internalFormatProvider; //Field offset: 0x28

	public abstract Encoding Encoding
	{
		 get { } //Length: 0
	}

	public virtual IFormatProvider FormatProvider
	{
		 get { } //Length: 104
	}

	public virtual string NewLine
	{
		 get { } //Length: 8
	}

	private static TextWriter() { }

	protected TextWriter() { }

	protected TextWriter(IFormatProvider formatProvider) { }

	public virtual void Close() { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	public virtual void Flush() { }

	public virtual Task FlushAsync() { }

	public abstract Encoding get_Encoding() { }

	public virtual IFormatProvider get_FormatProvider() { }

	public virtual string get_NewLine() { }

	public static TextWriter Synchronized(TextWriter writer) { }

	public virtual void Write(string format, object arg0, object arg1, object arg2) { }

	public virtual void Write(string value) { }

	public virtual void Write(char[] buffer) { }

	public virtual void Write(char value) { }

	public virtual void Write(char[] buffer, int index, int count) { }

	public virtual void Write(ReadOnlySpan<char> buffer) { }

	public virtual Task WriteAsync(char value) { }

	public virtual Task WriteAsync(string value) { }

	public virtual Task WriteAsync(char[] buffer, int index, int count) { }

	public virtual void WriteLine() { }

	public virtual void WriteLine(string value) { }

	public virtual void WriteLine(string format, object arg0) { }

	public virtual void WriteLine(string format, object arg0, object arg1, object arg2) { }

}

