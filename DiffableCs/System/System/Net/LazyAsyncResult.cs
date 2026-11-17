namespace System.Net;

internal class LazyAsyncResult : T4
{
	private static class HtmlEntities
	{
		private static readonly long[] entities; //Field offset: 0x0
		private static readonly char[] entities_values; //Field offset: 0x8

		private static HtmlEntities() { }

		private static long CalculateKeyValue(string s) { }

		public static char Lookup(string entity) { }

	}

	[ThreadStatic]
	private static ThreadContext t_ThreadContext; //Field offset: 0x80000000
	private const int c_HighBit = null; //Field offset: 0x0
	private const int c_ForceAsyncCount = null; //Field offset: 0x0
	private object m_AsyncObject; //Field offset: 0x10
	private object m_AsyncState; //Field offset: 0x18
	private AsyncCallback m_AsyncCallback; //Field offset: 0x20
	private object m_Result; //Field offset: 0x28
	private int m_ErrorCode; //Field offset: 0x30
	private int m_IntCompleted; //Field offset: 0x34
	private bool m_EndCalled; //Field offset: 0x38
	private bool m_UserEvent; //Field offset: 0x39
	private object m_Event; //Field offset: 0x40

	protected AsyncCallback AsyncCallback
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal object AsyncObject
	{
		 get { } //Length: 8
	}

	public object AsyncState
	{
		 get { } //Length: 8
	}

	public WaitHandle AsyncWaitHandle
	{
		 get { } //Length: 164
	}

	public bool CompletedSynchronously
	{
		 get { } //Length: 48
	}

	private static ThreadContext CurrentThreadContext
	{
		 get { } //Length: 148
	}

	internal bool EndCalled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int ErrorCode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool InternalPeekCompleted
	{
		 get { } //Length: 16
	}

	public bool IsCompleted
	{
		 get { } //Length: 48
	}

	internal object Result
	{
		 get { } //Length: 116
		 set { } //Length: 8
	}

	internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack) { }

	internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack, object result) { }

	protected virtual void Cleanup() { }

	protected virtual void Complete(nint userToken) { }

	[Conditional("DEBUG")]
	protected void DebugProtectState(bool protect) { }

	protected AsyncCallback get_AsyncCallback() { }

	internal object get_AsyncObject() { }

	public object get_AsyncState() { }

	public WaitHandle get_AsyncWaitHandle() { }

	public bool get_CompletedSynchronously() { }

	private static ThreadContext get_CurrentThreadContext() { }

	internal bool get_EndCalled() { }

	internal int get_ErrorCode() { }

	internal bool get_InternalPeekCompleted() { }

	public bool get_IsCompleted() { }

	internal object get_Result() { }

	internal void InternalCleanup() { }

	internal object InternalWaitForCompletion() { }

	internal void InvokeCallback(object result) { }

	internal void InvokeCallback() { }

	private bool LazilyCreateEvent(out ManualResetEvent waitHandle) { }

	protected void ProtectedInvokeCallback(object result, nint userToken) { }

	protected void set_AsyncCallback(AsyncCallback value) { }

	internal void set_EndCalled(bool value) { }

	internal void set_ErrorCode(int value) { }

	internal void set_Result(object value) { }

	private object WaitForCompletion(bool snap) { }

	private void WorkerThreadComplete(object state) { }

}

