namespace UnityEngine;

public sealed class ComputeBuffer : JsonConverter<<access_token>j__TPar>
{
	private struct WorkRequest
	{
		private readonly SendOrPostCallback m_DelagateCallback; //Field offset: 0x0
		private readonly object m_DelagateState; //Field offset: 0x8
		private readonly ManualResetEvent m_WaitHandle; //Field offset: 0x10

		public WorkRequest(SendOrPostCallback callback, object state, ManualResetEvent waitHandle = null) { }

		public void Invoke() { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	public int count
	{
		 get { } //Length: 76
	}

	public int stride
	{
		 get { } //Length: 76
	}

	public ComputeBuffer(int count, int stride) { }

	public ComputeBuffer(int count, int stride, ComputeBufferType type) { }

	private ComputeBuffer(int count, int stride, ComputeBufferType type, ComputeBufferMode usage, int stackDepth) { }

	private static void DestroyBuffer(ComputeBuffer buf) { }

	private static void DestroyBuffer_Injected(nint buf) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public int get_count() { }

	private static int get_count_Injected(nint _unity_self) { }

	public int get_stride() { }

	private static int get_stride_Injected(nint _unity_self) { }

	private static nint InitBuffer(int count, int stride, ComputeBufferType type, ComputeBufferMode usage) { }

	private void InternalSetData(Span<byte> data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	private static void InternalSetData_Injected(nint _unity_self, ref ManagedSpanWrapper data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	private void InternalSetNativeData(nint data, int nativeBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	private static void InternalSetNativeData_Injected(nint _unity_self, nint data, int nativeBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	public void Release() { }

	public void SetData(Array data) { }

	public void SetData(NativeArray<T> data) { }

	public void SetData(NativeArray<T> data, int nativeBufferStartIndex, int computeBufferStartIndex, int count) { }

}

