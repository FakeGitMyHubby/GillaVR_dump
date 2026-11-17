namespace System.Threading.Tasks;

internal static class TaskToApm
{
	private sealed class TaskWrapperAsyncResult : T
	{
		internal readonly Task Task; //Field offset: 0x10
		private readonly object _state; //Field offset: 0x18
		private readonly bool _completedSynchronously; //Field offset: 0x20

		private object System.IAsyncResult.AsyncState
		{
			 get { } //Length: 8
		}

		private WaitHandle System.IAsyncResult.AsyncWaitHandle
		{
			 get { } //Length: 164
		}

		private bool System.IAsyncResult.CompletedSynchronously
		{
			 get { } //Length: 8
		}

		private bool System.IAsyncResult.IsCompleted
		{
			 get { } //Length: 20
		}

		internal TaskWrapperAsyncResult(Task task, object state, bool completedSynchronously) { }

		private object System.IAsyncResult.get_AsyncState() { }

		private WaitHandle System.IAsyncResult.get_AsyncWaitHandle() { }

		private bool System.IAsyncResult.get_CompletedSynchronously() { }

		private bool System.IAsyncResult.get_IsCompleted() { }

	}

	private struct VolatileObject
	{
		public object Value; //Field offset: 0x0

	}


	public static IAsyncResult Begin(Task task, AsyncCallback callback, object state) { }

	public static void End(IAsyncResult asyncResult) { }

	public static TResult End(IAsyncResult asyncResult) { }

	private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult) { }

}

