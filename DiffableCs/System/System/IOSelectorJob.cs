namespace System;

internal class IOSelectorJob : IEnumerator<Match>
{
	private IOOperation operation; //Field offset: 0x10
	private IOAsyncCallback callback; //Field offset: 0x18
	private IOAsyncResult state; //Field offset: 0x20

	public IOSelectorJob(IOOperation operation, IOAsyncCallback callback, IOAsyncResult state) { }

	public void MarkDisposed() { }

	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

}

