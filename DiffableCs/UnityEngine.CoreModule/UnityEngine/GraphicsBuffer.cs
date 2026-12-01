namespace UnityEngine;

public sealed class GraphicsBuffer : T
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(MaterialPropertyBlock materialPropertyBlock) { }

	}

	public struct IndirectDrawIndexedArgs
	{
		private uint <indexCountPerInstance>k__BackingField; //Field offset: 0x0
		private uint <instanceCount>k__BackingField; //Field offset: 0x4
		private uint <startIndex>k__BackingField; //Field offset: 0x8
		private uint <baseVertexIndex>k__BackingField; //Field offset: 0xC
		private uint <startInstance>k__BackingField; //Field offset: 0x10

		public uint indexCountPerInstance
		{
			 set { } //Length: 8
		}

		public uint instanceCount
		{
			 set { } //Length: 8
		}

		public void set_indexCountPerInstance(uint value) { }

		public void set_instanceCount(uint value) { }

	}

	public enum Target : int
	{
		Vertex = null,
		Index = null,
		CopySource = null,
		CopyDestination = null,
		Structured = null,
		Raw = null,
		Append = null,
		Counter = null,
		IndirectArguments = null,
		Constant = null,
	}

	public enum UsageFlags : int
	{
		None = null,
		LockBufferForWrite = null,
	}

	internal nint m_Ptr; //Field offset: 0x10

	public GraphicsBufferHandle bufferHandle
	{
		 get { } //Length: 96
	}

	public int count
	{
		 get { } //Length: 80
	}

	public string name
	{
		 set { } //Length: 4
	}

	public int stride
	{
		 get { } //Length: 80
	}

	public UsageFlags usageFlags
	{
		 get { } //Length: 4
	}

	private GraphicsBuffer(nint ptr) { }

	public GraphicsBuffer(Target target, int count, int stride) { }

	public GraphicsBuffer(Target target, UsageFlags usageFlags, int count, int stride) { }

	private void* BeginBufferWrite(int offset = null, int size = null) { }

	private static void* BeginBufferWrite_Injected(nint _unity_self, int offset, int size) { }

	private static void DestroyBuffer(GraphicsBuffer buf) { }

	private static void DestroyBuffer_Injected(nint buf) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	private void EndBufferWrite(int bytesWritten = null) { }

	private static void EndBufferWrite_Injected(nint _unity_self, int bytesWritten) { }

	protected override void Finalize() { }

	public GraphicsBufferHandle get_bufferHandle() { }

	private static void get_bufferHandle_Injected(nint _unity_self, out GraphicsBufferHandle ret) { }

	public int get_count() { }

	private static int get_count_Injected(nint _unity_self) { }

	public int get_stride() { }

	private static int get_stride_Injected(nint _unity_self) { }

	public UsageFlags get_usageFlags() { }

	public void GetData(Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count) { }

	public nint GetNativeBufferPtr() { }

	private static nint GetNativeBufferPtr_Injected(nint _unity_self) { }

	private UsageFlags GetUsageFlags() { }

	private static UsageFlags GetUsageFlags_Injected(nint _unity_self) { }

	private static bool HasVertexOrIndex(Target target) { }

	private static nint InitBuffer(Target target, UsageFlags usageFlags, int count, int stride) { }

	private void InternalGetData(Span<byte> data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	private static void InternalGetData_Injected(nint _unity_self, ref ManagedSpanWrapper data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	private void InternalInitialization(Target target, UsageFlags usageFlags, int count, int stride) { }

	private void InternalSetData(Span<byte> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private static void InternalSetData_Injected(nint _unity_self, ref ManagedSpanWrapper data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private void InternalSetNativeData(nint data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private static void InternalSetNativeData_Injected(nint _unity_self, nint data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	private static bool IsCopyOnly(Target target) { }

	public bool IsValid() { }

	private static bool IsValidBuffer(GraphicsBuffer buf) { }

	private static bool IsValidBuffer_Injected(nint buf) { }

	public NativeArray<T> LockBufferForWrite(int bufferStartIndex, int count) { }

	public void Release() { }

	private static bool RequiresCompute(Target target) { }

	public void set_name(string value) { }

	public void SetData(NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	public void SetData(Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	public void SetData(NativeArray<T> data) { }

	public void SetData(Array data) { }

	private void SetName(string name) { }

	private static void SetName_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	public void UnlockBufferAfterWrite(int countWritten) { }

}

