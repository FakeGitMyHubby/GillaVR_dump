namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
internal struct HashMapHelper`1
{
	public struct ReadOnly
	{
		[NativeDisableUnsafePtrRestriction]
		public readonly ulong* Ptr; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x8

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

		internal ReadOnly(ulong* ptr, int length) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		[IsReadOnly]
		private void CheckArgs(int pos, int numBits) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		[IsReadOnly]
		private void CheckArgsPosCount(int begin, int count, int numBits) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		[IsReadOnly]
		private void CheckArgsUlong(int pos, int numBits) { }

		[IsReadOnly]
		public int CountBits(int pos, int numBits = null) { }

		[IsReadOnly]
		public int Find(int pos, int numBits) { }

		[IsReadOnly]
		public int Find(int pos, int count, int numBits) { }

		[IsReadOnly]
		public bool get_IsCreated() { }

		[IsReadOnly]
		public bool get_IsEmpty() { }

		[IsReadOnly]
		public ulong GetBits(int pos, int numBits = null) { }

		[IsReadOnly]
		public bool IsSet(int pos) { }

		[IsReadOnly]
		public bool TestAll(int pos, int numBits = null) { }

		[IsReadOnly]
		public bool TestAny(int pos, int numBits = null) { }

		[IsReadOnly]
		public bool TestNone(int pos, int numBits = null) { }

	}

	internal const int kMinCapacity = null; //Field offset: 0x0
	internal const int kMaxCapacity = null; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal byte* Ptr; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal TKey* Keys; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal int* Next; //Field offset: 0x0
	[NativeDisableUnsafePtrRestriction]
	internal int* Buckets; //Field offset: 0x0
	internal int Count; //Field offset: 0x0
	internal int Capacity; //Field offset: 0x0
	internal int Log2MinGrowth; //Field offset: 0x0
	internal int BucketCapacity; //Field offset: 0x0
	internal int AllocatedIndex; //Field offset: 0x0
	internal int FirstFreeIdx; //Field offset: 0x0
	internal int SizeOfTValue; //Field offset: 0x0
	internal AllocatorHandle Allocator; //Field offset: 0x0

	internal bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	internal bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 68
	}

	internal static HashMapHelper<TKey>* Alloc(int capacity, int sizeOfValueT, int minGrowth, AllocatorHandle allocator) { }

	internal int CalcCapacityCeilPow2(int capacity) { }

	internal static long CalculateDataSize(int capacity, int bucketCapacity, int sizeOfTValue, out long outKeyOffset, out long outNextOffset, out long outBucketOffset) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckCapacity(int capacity) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckIndexOutOfBounds(int idx) { }

	internal void Clear() { }

	internal void Dispose() { }

	internal int Find(TKey key) { }

	internal static void Free(HashMapHelper<TKey>* data) { }

	[IsReadOnly]
	internal bool get_IsCreated() { }

	[IsReadOnly]
	internal bool get_IsEmpty() { }

	private int GetBucket(in TKey key) { }

	internal static int GetBucketSize(int capacity) { }

	[IsReadOnly]
	internal int GetCount() { }

	internal NativeArray<TKey> GetKeyArray(AllocatorHandle allocator) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	internal NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	internal NativeArray<TValue> GetValueArray(AllocatorHandle allocator) { }

	internal void Init(int capacity, int sizeOfValueT, int minGrowth, AllocatorHandle allocator) { }

	internal bool MoveNext(ref int bucketIndex, ref int nextIndex, out int index) { }

	internal bool MoveNextSearch(ref int bucketIndex, ref int nextIndex, out int index) { }

	internal void Resize(int newCapacity) { }

	internal void ResizeExact(int newCapacity, int newBucketCapacity) { }

	internal void TrimExcess() { }

	internal int TryAdd(in TKey key) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	internal bool TryGetValue(TKey key, out TValue item) { }

	internal int TryRemove(TKey key) { }

}

