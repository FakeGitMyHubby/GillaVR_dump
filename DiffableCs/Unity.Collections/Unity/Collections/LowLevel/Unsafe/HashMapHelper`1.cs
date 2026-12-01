namespace Unity.Collections.LowLevel.Unsafe;

internal struct HashMapHelper`1
{
	public struct ReadOnly
	{
		public readonly ulong* Ptr; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x8

		public bool IsCreated
		{
			 get { } //Length: 16
		}

		public bool IsEmpty
		{
			 get { } //Length: 32
		}

		internal ReadOnly(ulong* ptr, int length) { }

		private void CheckArgs(int pos, int numBits) { }

		private void CheckArgsPosCount(int begin, int count, int numBits) { }

		private void CheckArgsUlong(int pos, int numBits) { }

		public int CountBits(int pos, int numBits = null) { }

		public int Find(int pos, int numBits) { }

		public int Find(int pos, int count, int numBits) { }

		public bool get_IsCreated() { }

		public bool get_IsEmpty() { }

		public ulong GetBits(int pos, int numBits = null) { }

		public bool IsSet(int pos) { }

		public bool TestAll(int pos, int numBits = null) { }

		public bool TestAny(int pos, int numBits = null) { }

		public bool TestNone(int pos, int numBits = null) { }

	}

	internal const int kMinCapacity = null; //Field offset: 0x0
	internal const int kMaxCapacity = null; //Field offset: 0x0
	internal byte* Ptr; //Field offset: 0x0
	internal TValue* Keys; //Field offset: 0x0
	internal int* Next; //Field offset: 0x0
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
		 get { } //Length: 16
	}

	internal bool IsEmpty
	{
		 get { } //Length: 68
	}

	internal static HashMapHelper<TValue>* Alloc(int capacity, int sizeOfValueT, int minGrowth, AllocatorHandle allocator) { }

	internal int CalcCapacityCeilPow2(int capacity) { }

	internal static long CalculateDataSize(int capacity, int bucketCapacity, int sizeOfTValue, out long outKeyOffset, out long outNextOffset, out long outBucketOffset) { }

	private static void CheckCapacity(int capacity) { }

	private void CheckIndexOutOfBounds(int idx) { }

	internal void Clear() { }

	internal void Dispose() { }

	internal int Find(TValue key) { }

	internal static void Free(HashMapHelper<TValue>* data) { }

	internal bool get_IsCreated() { }

	internal bool get_IsEmpty() { }

	private int GetBucket(in TValue key) { }

	internal static int GetBucketSize(int capacity) { }

	internal int GetCount() { }

	internal NativeArray<TValue> GetKeyArray(AllocatorHandle allocator) { }

	internal NativeKeyValueArrays<TValue, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

	internal NativeArray<T> GetValueArray(AllocatorHandle allocator) { }

	internal void Init(int capacity, int sizeOfValueT, int minGrowth, AllocatorHandle allocator) { }

	internal bool MoveNext(ref int bucketIndex, ref int nextIndex, out int index) { }

	internal bool MoveNextSearch(ref int bucketIndex, ref int nextIndex, out int index) { }

	internal void Resize(int newCapacity) { }

	internal void ResizeExact(int newCapacity, int newBucketCapacity) { }

	internal void TrimExcess() { }

	internal int TryAdd(in TValue key) { }

	internal bool TryGetValue(TValue key, out T item) { }

	internal int TryRemove(TValue key) { }

}

