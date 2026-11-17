namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, IsCreated = {IsCreated}")]
[DebuggerTypeProxy(typeof(UnsafeBitArrayDebugView))]
[GenerateTestsForBurstCompatibility]
public struct UnsafeBitArray : Func<SubsystemEntry<TInitDelegate, TCleanupDelegate>, TInitDelegate>, T
{
	[GenerateTestsForBurstCompatibility]
	public struct Reader
	{
		public readonly byte* Ptr; //Field offset: 0x0
		public readonly int Size; //Field offset: 0x8
		public int Offset; //Field offset: 0xC

		public bool EndOfBuffer
		{
			 get { } //Length: 16
		}

		public Reader(ref UnsafeAppendBuffer buffer) { }

		public Reader(void* ptr, int length) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckBounds(int structSize) { }

		public bool get_EndOfBuffer() { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void ReadNext(out T value) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public T ReadNext() { }

		public void* ReadNext(int structSize) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void ReadNext(out NativeArray<T> value, AllocatorHandle allocator) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void* ReadNextArray(out int length) { }

	}

	public const int MaxCapacity = null; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	public ulong* Ptr; //Field offset: 0x0
	public int Length; //Field offset: 0x8
	public int Capacity; //Field offset: 0xC
	public AllocatorHandle Allocator; //Field offset: 0x10

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 32
	}

	public UnsafeBitArray(void* ptr, int sizeInBytes, AllocatorHandle allocator = null) { }

	public UnsafeBitArray(int numBits, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	internal static UnsafeBitArray* Alloc(AllocatorHandle allocator) { }

	public ReadOnly AsReadOnly() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckArgs(int pos, int numBits) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckArgsCopy(ref UnsafeBitArray dstBitArray, int dstPos, ref UnsafeBitArray srcBitArray, int srcPos, int numBits) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckArgsPosCount(int begin, int count, int numBits) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckArgsUlong(int pos, int numBits) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckSizeMultipleOf8(int sizeInBytes) { }

	public void Clear() { }

	public void Copy(int dstPos, int srcPos, int numBits) { }

	public void Copy(int dstPos, ref UnsafeBitArray srcBitArray, int srcPos, int numBits) { }

	internal void CopyUlong(int dstPos, ref UnsafeBitArray srcBitArray, int srcPos, int numBits) { }

	public int CountBits(int pos, int numBits = null) { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Dispose() { }

	public int Find(int pos, int count, int numBits) { }

	public int Find(int pos, int numBits) { }

	internal static void Free(UnsafeBitArray* data, AllocatorHandle allocator) { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	public ulong GetBits(int pos, int numBits = null) { }

	public bool IsSet(int pos) { }

	private void Realloc(int capacityInBits) { }

	public void Resize(int numBits, NativeArrayOptions options = null) { }

	public void Set(int pos, bool value) { }

	public static void Set(ulong* ptr, int pos, bool value) { }

	public void SetBits(int pos, bool value, int numBits) { }

	public void SetBits(int pos, ulong value, int numBits = null) { }

	public void SetCapacity(int capacityInBits) { }

	public bool TestAll(int pos, int numBits = null) { }

	public bool TestAny(int pos, int numBits = null) { }

	public bool TestNone(int pos, int numBits = null) { }

	public void TrimExcess() { }

}

