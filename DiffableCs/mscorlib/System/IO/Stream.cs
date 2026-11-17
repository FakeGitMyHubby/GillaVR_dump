namespace System.IO;

public abstract class Stream : MarshalByRefObject, TResult
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ManualResetEvent> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ManualResetEvent <get_AsyncWaitHandle>b__12_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SemaphoreSlim> <>9__4_0; //Field offset: 0x8
		public static Action<object> <>9__37_0; //Field offset: 0x10
		public static Func<object, int> <>9__40_0; //Field offset: 0x18
		public static Func<Stream, ReadWriteParameters, AsyncCallback, object, IAsyncResult> <>9__45_0; //Field offset: 0x20
		public static Func<Stream, IAsyncResult, int> <>9__45_1; //Field offset: 0x28
		public static Func<object, int> <>9__48_0; //Field offset: 0x30
		public static Action<Task, object> <>9__49_0; //Field offset: 0x38
		public static Func<Stream, ReadWriteParameters, AsyncCallback, object, IAsyncResult> <>9__58_0; //Field offset: 0x40
		public static Func<Stream, IAsyncResult, VoidTaskResult> <>9__58_1; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal IAsyncResult <BeginEndReadAsync>b__45_0(Stream stream, ReadWriteParameters args, AsyncCallback callback, object state) { }

		internal int <BeginEndReadAsync>b__45_1(Stream stream, IAsyncResult asyncResult) { }

		internal IAsyncResult <BeginEndWriteAsync>b__58_0(Stream stream, ReadWriteParameters args, AsyncCallback callback, object state) { }

		internal VoidTaskResult <BeginEndWriteAsync>b__58_1(Stream stream, IAsyncResult asyncResult) { }

		internal int <BeginReadInternal>b__40_0(object <p0>) { }

		internal int <BeginWriteInternal>b__48_0(object <p0>) { }

		internal SemaphoreSlim <EnsureAsyncActiveSemaphoreInitialized>b__4_0() { }

		internal void <FlushAsync>b__37_0(object state) { }

		internal void <RunReadWriteTaskWhenReady>b__49_0(Task t, object state) { }

	}

	[CompilerGenerated]
	private struct <FinishWriteAsync>d__57 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task writeTask; //Field offset: 0x20
		public byte[] localBuffer; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class NullStream : Stream
	{
		private static readonly Task<int> s_zeroTask; //Field offset: 0x0

		public override bool CanRead
		{
			 get { } //Length: 8
		}

		public override bool CanSeek
		{
			 get { } //Length: 8
		}

		public override bool CanWrite
		{
			 get { } //Length: 8
		}

		public override long Length
		{
			 get { } //Length: 8
		}

		public override long Position
		{
			 get { } //Length: 8
			 set { } //Length: 4
		}

		private static NullStream() { }

		internal NullStream() { }

		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

		public override void CopyTo(Stream destination, int bufferSize) { }

		protected override void Dispose(bool disposing) { }

		public override int EndRead(IAsyncResult asyncResult) { }

		public override void EndWrite(IAsyncResult asyncResult) { }

		public override void Flush() { }

		public override Task FlushAsync(CancellationToken cancellationToken) { }

		public override bool get_CanRead() { }

		public override bool get_CanSeek() { }

		public override bool get_CanWrite() { }

		public override long get_Length() { }

		public override long get_Position() { }

		public override int Read(byte[] buffer, int offset, int count) { }

		public override int Read(Span<byte> buffer) { }

		public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = null) { }

		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

		public override int ReadByte() { }

		public override long Seek(long offset, SeekOrigin origin) { }

		public override void set_Position(long value) { }

		public override void SetLength(long length) { }

		public override void Write(byte[] buffer, int offset, int count) { }

		public override void Write(ReadOnlySpan<byte> buffer) { }

		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

		public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = null) { }

		public override void WriteByte(byte value) { }

	}

	private struct ReadWriteParameters
	{
		internal byte[] Buffer; //Field offset: 0x0
		internal int Offset; //Field offset: 0x8
		internal int Count; //Field offset: 0xC

	}

	private sealed class ReadWriteTask : TSource
	{
		private static ContextCallback s_invokeAsyncCallback; //Field offset: 0x0
		internal readonly bool _isRead; //Field offset: 0x54
		internal readonly bool _apm; //Field offset: 0x55
		internal Stream _stream; //Field offset: 0x58
		internal byte[] _buffer; //Field offset: 0x60
		internal readonly int _offset; //Field offset: 0x68
		internal readonly int _count; //Field offset: 0x6C
		private AsyncCallback _callback; //Field offset: 0x70
		private ExecutionContext _context; //Field offset: 0x78

		private bool System.Threading.Tasks.ITaskCompletionAction.InvokeMayRunArbitraryCode
		{
			 get { } //Length: 8
		}

		public ReadWriteTask(bool isRead, bool apm, Func<object, int> function, object state, Stream stream, byte[] buffer, int offset, int count, AsyncCallback callback) { }

		internal void ClearBeginState() { }

		private static void InvokeAsyncCallback(object completedTask) { }

		private bool System.Threading.Tasks.ITaskCompletionAction.get_InvokeMayRunArbitraryCode() { }

		private void System.Threading.Tasks.ITaskCompletionAction.Invoke(Task completingTask) { }

	}

	private sealed class SynchronousAsyncResult : T
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Action<object> <>9__56_0; //Field offset: 0x8
			public static Action<object> <>9__57_0; //Field offset: 0x10
			public static Action<object> <>9__59_0; //Field offset: 0x18
			public static Action<object> <>9__67_0; //Field offset: 0x20

			private static <>c() { }

			public <>c() { }

			internal void <FlushAsync>b__67_0(object state) { }

			internal void <WriteAsync>b__56_0(object state) { }

			internal void <WriteAsync>b__57_0(object state) { }

			internal void <WriteAsync>b__59_0(object state) { }

		}

		private readonly object _stateObject; //Field offset: 0x10
		private readonly bool _isWrite; //Field offset: 0x18
		private ManualResetEvent _waitHandle; //Field offset: 0x20
		private ExceptionDispatchInfo _exceptionInfo; //Field offset: 0x28
		private bool _endXxxCalled; //Field offset: 0x30
		private int _bytesRead; //Field offset: 0x34

		public object AsyncState
		{
			 get { } //Length: 8
		}

		public WaitHandle AsyncWaitHandle
		{
			 get { } //Length: 248
		}

		public bool CompletedSynchronously
		{
			 get { } //Length: 8
		}

		public bool IsCompleted
		{
			 get { } //Length: 8
		}

		internal SynchronousAsyncResult(int bytesRead, object asyncStateObject) { }

		internal SynchronousAsyncResult(object asyncStateObject) { }

		internal SynchronousAsyncResult(Exception ex, object asyncStateObject, bool isWrite) { }

		internal static int EndRead(IAsyncResult asyncResult) { }

		internal static void EndWrite(IAsyncResult asyncResult) { }

		public object get_AsyncState() { }

		public WaitHandle get_AsyncWaitHandle() { }

		public bool get_CompletedSynchronously() { }

		public bool get_IsCompleted() { }

		internal void ThrowIfError() { }

	}

	public static readonly Stream Null; //Field offset: 0x0
	private ReadWriteTask _activeReadWriteTask; //Field offset: 0x18
	private SemaphoreSlim _asyncActiveSemaphore; //Field offset: 0x20

	public abstract bool CanRead
	{
		 get { } //Length: 0
	}

	public abstract bool CanSeek
	{
		 get { } //Length: 0
	}

	public virtual bool CanTimeout
	{
		 get { } //Length: 8
	}

	public abstract bool CanWrite
	{
		 get { } //Length: 0
	}

	public abstract long Length
	{
		 get { } //Length: 0
	}

	public abstract long Position
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public virtual int ReadTimeout
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public virtual int WriteTimeout
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	private static Stream() { }

	protected Stream() { }

	[AsyncStateMachine(typeof(<<ReadAsync>g__FinishReadAsync|44_0>d))]
	[CompilerGenerated]
	internal static ValueTask<int> <ReadAsync>g__FinishReadAsync|44_0(Task<int> readTask, byte[] localBuffer, Memory<byte> localDestination) { }

	private Task<int> BeginEndReadAsync(byte[] buffer, int offset, int count) { }

	private Task BeginEndWriteAsync(byte[] buffer, int offset, int count) { }

	public virtual IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	internal IAsyncResult BeginReadInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously, bool apm) { }

	public virtual IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	internal IAsyncResult BeginWriteInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously, bool apm) { }

	internal IAsyncResult BlockingBeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	internal IAsyncResult BlockingBeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	internal static int BlockingEndRead(IAsyncResult asyncResult) { }

	internal static void BlockingEndWrite(IAsyncResult asyncResult) { }

	public virtual void Close() { }

	public void CopyTo(Stream destination) { }

	public virtual void CopyTo(Stream destination, int bufferSize) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual int EndRead(IAsyncResult asyncResult) { }

	public virtual void EndWrite(IAsyncResult asyncResult) { }

	internal SemaphoreSlim EnsureAsyncActiveSemaphoreInitialized() { }

	private void FinishTrackingAsyncOperation() { }

	[AsyncStateMachine(typeof(<FinishWriteAsync>d__57))]
	private Task FinishWriteAsync(Task writeTask, byte[] localBuffer) { }

	public abstract void Flush() { }

	public virtual Task FlushAsync(CancellationToken cancellationToken) { }

	public abstract bool get_CanRead() { }

	public abstract bool get_CanSeek() { }

	public virtual bool get_CanTimeout() { }

	public abstract bool get_CanWrite() { }

	public abstract long get_Length() { }

	public abstract long get_Position() { }

	public virtual int get_ReadTimeout() { }

	public virtual int get_WriteTimeout() { }

	private int GetCopyBufferSize() { }

	private bool HasOverriddenBeginEndRead() { }

	private bool HasOverriddenBeginEndWrite() { }

	public abstract int Read(byte[] buffer, int offset, int count) { }

	public virtual int Read(Span<byte> buffer) { }

	public Task<int> ReadAsync(byte[] buffer, int offset, int count) { }

	public virtual ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = null) { }

	public virtual Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public virtual int ReadByte() { }

	private void RunReadWriteTask(ReadWriteTask readWriteTask) { }

	private void RunReadWriteTaskWhenReady(Task asyncWaiter, ReadWriteTask readWriteTask) { }

	public abstract long Seek(long offset, SeekOrigin origin) { }

	public abstract void set_Position(long value) { }

	public virtual void set_ReadTimeout(int value) { }

	public virtual void set_WriteTimeout(int value) { }

	public abstract void SetLength(long value) { }

	public virtual void Write(ReadOnlySpan<byte> buffer) { }

	public abstract void Write(byte[] buffer, int offset, int count) { }

	public virtual ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = null) { }

	public virtual Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public Task WriteAsync(byte[] buffer, int offset, int count) { }

	public virtual void WriteByte(byte value) { }

}

