namespace System.Net;

internal class ContextAwareResult : LazyAsyncResult
{
	private sealed class SafeDeflateStreamHandle : SafeHandle
	{

		public override bool IsInvalid
		{
			 get { } //Length: 16
		}

		private SafeDeflateStreamHandle() { }

		public override bool get_IsInvalid() { }

		protected override bool ReleaseHandle() { }

	}

	[Flags]
	private enum StateFlags : byte
	{
		None = null,
		CaptureIdentity = null,
		CaptureContext = null,
		ThreadSafeContextCopy = null,
		PostBlockStarted = null,
		PostBlockFinished = null,
	}

	private ExecutionContext _context; //Field offset: 0x48
	private object _lock; //Field offset: 0x50
	private StateFlags _flags; //Field offset: 0x58

	internal ExecutionContext ContextCopy
	{
		 get { } //Length: 692
	}

	internal virtual EndPoint RemoteEndPoint
	{
		 get { } //Length: 8
	}

	internal ContextAwareResult(object myObject, object myState, AsyncCallback myCallBack) { }

	internal ContextAwareResult(bool captureIdentity, bool forceCaptureContext, object myObject, object myState, AsyncCallback myCallBack) { }

	internal ContextAwareResult(bool captureIdentity, bool forceCaptureContext, bool threadSafeContextCopy, object myObject, object myState, AsyncCallback myCallBack) { }

	private bool CaptureOrComplete(ref ExecutionContext cachedContext, bool returnContext) { }

	protected override void Cleanup() { }

	private void CleanupInternal() { }

	protected override void Complete(nint userToken) { }

	private void CompleteCallback() { }

	internal bool FinishPostingAsyncOp() { }

	internal bool FinishPostingAsyncOp(ref CallbackClosure closure) { }

	internal ExecutionContext get_ContextCopy() { }

	internal virtual EndPoint get_RemoteEndPoint() { }

	private void SafeCaptureIdentity() { }

	internal object StartPostingAsyncOp() { }

	internal object StartPostingAsyncOp(bool lockCapture) { }

}

