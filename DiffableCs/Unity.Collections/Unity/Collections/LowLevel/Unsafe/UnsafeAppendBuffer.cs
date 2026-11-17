namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
public struct UnsafeAppendBuffer : Func<KeyValuePair<string, JsonValue>, string>, T
{
	internal static class Hash128Long_00000ADA$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(byte* input, byte* dest, long length, byte* secret, out uint4 result) { }

	}

	[NativeDisableUnsafePtrRestriction]
	public byte* Ptr; //Field offset: 0x0
	public int Length; //Field offset: 0x8
	public int Capacity; //Field offset: 0xC
	public AllocatorHandle Allocator; //Field offset: 0x10
	public readonly int Alignment; //Field offset: 0x14

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public UnsafeAppendBuffer(int initialCapacity, int alignment, AllocatorHandle allocator) { }

	public UnsafeAppendBuffer(void* ptr, int length) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public void Add(NativeArray<T> value) { }

	public void Add(void* ptr, int structSize) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public void Add(T value) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public void AddArray(void* ptr, int length) { }

	public Reader AsReader() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckAlignment(int alignment) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public T Pop() { }

	public void Pop(void* ptr, int structSize) { }

	public void Reset() { }

	public void ResizeUninitialized(int length) { }

	public void SetCapacity(int capacity) { }

}

