namespace UnityEngine.Rendering;

public static class CommandBufferPool
{
	public delegate HistoryRequestDelegate
	{

		public HistoryRequestDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(IPerFrameHistoryAccessTracker historyAccess, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(IPerFrameHistoryAccessTracker historyAccess) { }

	}

	private static ObjectPool<CommandBuffer> s_BufferPool; //Field offset: 0x0

	private static CommandBufferPool() { }

	public static CommandBuffer Get() { }

	public static CommandBuffer Get(string name) { }

	public static void Release(CommandBuffer buffer) { }

}

