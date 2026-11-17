namespace Fusion;

public sealed class Allocator : Action<GetPlayerTagsResult>
{
	private static class AllocatorBucketSize
	{
		public static readonly int[] Sizes; //Field offset: 0x0

		private static AllocatorBucketSize() { }

	}

	private struct Block
	{
		public int Prev; //Field offset: 0x0
		public int Next; //Field offset: 0x4
		public int Bucket; //Field offset: 0x8
		public Ptr SegmentsFree; //Field offset: 0xC
		public int SegmentsUsed; //Field offset: 0x10
		public int SegmentsAllocated; //Field offset: 0x14
		public readonly int Index; //Field offset: 0x18
		public int AllocCount; //Field offset: 0x1C

		public Block(int index) { }

		public bool SegmentsFreeContains(in Allocator a, Ptr ptr) { }

		public int SegmentsFreeCount(in Allocator a) { }

		[IsReadOnly]
		public override string ToString() { }

	}

	private struct BlockList
	{
		public const int SIZE = null; //Field offset: 0x0
		public const int WORD_COUNT = null; //Field offset: 0x0
		internal const int BYTE_OF_HEAD = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_HEAD = null; //Field offset: 0x0
		internal const int BYTE_OF_TAIL = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_TAIL = null; //Field offset: 0x0
		private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
		public int Head; //Field offset: 0x0
		public int Tail; //Field offset: 0x4

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		public BlockList() { }

		public void AddFirst(in Allocator a, ref Block item) { }

		public void AddLast(in Allocator a, ref Block item) { }

		[IsReadOnly]
		public bool Contains(in Allocator a, ref Block item) { }

		[Conditional("DEBUG")]
		[IsReadOnly]
		private void DebugVerifyListIntegrity(in Allocator a) { }

		[IsReadOnly]
		public bool get_IsEmpty() { }

		public void MoveFirst(in Allocator a, ref Block item) { }

		public void MoveLast(in Allocator a, ref Block item) { }

		public void Remove(in Allocator a, ref Block item) { }

		public Block RemoveHead(in Allocator a) { }

		[IsReadOnly]
		public override string ToString() { }

	}

	[IsReadOnly]
	private struct Bucket
	{
		public const int SIZE = null; //Field offset: 0x0
		public const int WORD_COUNT = null; //Field offset: 0x0
		internal const int BYTE_OF_INDEX = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_INDEX = null; //Field offset: 0x0
		internal const int BYTE_OF_SEGMENT_STRIDE = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_SEGMENT_STRIDE = null; //Field offset: 0x0
		internal const int BYTE_OF_SEGMENT_WORD_COUNT = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_SEGMENT_WORD_COUNT = null; //Field offset: 0x0
		internal const int BYTE_OF_SEGMENT_CAPACITY = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_SEGMENT_CAPACITY = null; //Field offset: 0x0
		private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
		public readonly int Index; //Field offset: 0x0
		public readonly int SegmentStride; //Field offset: 0x4
		public readonly int SegmentWordCount; //Field offset: 0x8
		public readonly int SegmentCapacity; //Field offset: 0xC

		public Bucket(int index, int stride, int wordCount, int capacity) { }

		public static Bucket Create(int index, int wordCount, Config config) { }

		public override string ToString() { }

	}

	public struct Config
	{
		public const PageSizes DEFAULT_BLOCK_SHIFT = null; //Field offset: 0x0
		public const int DEFAULT_BLOCK_COUNT = null; //Field offset: 0x0
		public const int SIZE = null; //Field offset: 0x0
		public const int WORD_COUNT = null; //Field offset: 0x0
		internal const int BYTE_OF_BLOCK_SHIFT = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_BLOCK_SHIFT = null; //Field offset: 0x0
		internal const int BYTE_OF_BLOCK_COUNT = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_BLOCK_COUNT = null; //Field offset: 0x0
		internal const int BYTE_OF_GLOBALS_SIZE = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_GLOBALS_SIZE = null; //Field offset: 0x0
		private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
		public int BlockShift; //Field offset: 0x0
		public int BlockCount; //Field offset: 0x4
		public int GlobalsSize; //Field offset: 0x8

		public int BlockByteSize
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		public int BlockWordCount
		{
			[IsReadOnly]
			 get { } //Length: 104
		}

		public int HeapSizeAllocated
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		public int HeapSizeUsable
		{
			[IsReadOnly]
			 get { } //Length: 12
		}

		public Config(PageSizes shift, int count, int globalsSize) { }

		[IsReadOnly]
		public bool Equals(Config other) { }

		[IsReadOnly]
		public override bool Equals(object obj) { }

		[IsReadOnly]
		public int get_BlockByteSize() { }

		[IsReadOnly]
		public int get_BlockWordCount() { }

		[IsReadOnly]
		public int get_HeapSizeAllocated() { }

		[IsReadOnly]
		public int get_HeapSizeUsable() { }

		[IsReadOnly]
		public override int GetHashCode() { }

		[IsReadOnly]
		public override string ToString() { }

	}

	public sealed class EqualityComparer : T
	{

		public EqualityComparer() { }

		public bool Equals(Ptr x, Ptr y) { }

		public int GetHashCode(Ptr obj) { }

	}

	[NetworkStructWeaved(1)]
	private struct Ptr : Action<GetPlayerStatisticsResult>, T
	{
		public const int SIZE = null; //Field offset: 0x0
		public const int WORD_COUNT = null; //Field offset: 0x0
		internal const int BYTE_OF_ADDRESS = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_ADDRESS = null; //Field offset: 0x0
		private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
		public int Address; //Field offset: 0x0

		public static Ptr Null
		{
			 get { } //Length: 8
		}

		[IsReadOnly]
		public bool Equals(Ptr other) { }

		[IsReadOnly]
		public override bool Equals(object obj) { }

		public static Ptr get_Null() { }

		[IsReadOnly]
		public override int GetHashCode() { }

		public static Ptr op_Addition(Ptr p, int v) { }

		public static bool op_Equality(Ptr a, Ptr b) { }

		public static bool op_Implicit(Ptr a) { }

		public static bool op_Inequality(Ptr a, Ptr b) { }

		public static Ptr op_Subtraction(Ptr p, int v) { }

		[IsReadOnly]
		public override string ToString() { }

	}

	private const int WORD_SHIFT = null; //Field offset: 0x0
	private const ulong SentinelLeadingPattern = null; //Field offset: 0x0
	private const int SentinelTrailingSize = null; //Field offset: 0x0
	private const int SentinelLeadingSize = null; //Field offset: 0x0
	private const ulong SentinelTrailingPattern = null; //Field offset: 0x0
	private const int PTR_SIZE = null; //Field offset: 0x0
	public const byte BUCKET_INVALID = null; //Field offset: 0x0
	private const int BLOCK_INVALID = null; //Field offset: 0x0
	public const int REPLICATE_WORD_ALIGN = null; //Field offset: 0x0
	public const int REPLICATE_WORD_SIZE = null; //Field offset: 0x0
	public const int REPLICATE_WORD_SHIFT = null; //Field offset: 0x0
	public const int HEAP_ALIGNMENT = null; //Field offset: 0x0
	internal const byte PATTERN = null; //Field offset: 0x0
	private const int WORD_BYTE_SIZE = null; //Field offset: 0x0
	public const int BUCKET_COUNT = null; //Field offset: 0x0
	private byte* _root; //Field offset: 0x10
	private byte* _heap; //Field offset: 0x18
	private readonly Block[] _blocks; //Field offset: 0x20
	private BlockList _blocksFreeList; //Field offset: 0x28
	private readonly Bucket[] _buckets; //Field offset: 0x30
	private readonly byte[] _bucketsMap; //Field offset: 0x38
	private readonly BlockList[] _bucketsLists; //Field offset: 0x40
	private readonly Config _config; //Field offset: 0x48
	private HashSet<nint> _allocated; //Field offset: 0x58

	internal Config Configuration
	{
		 get { } //Length: 16
	}

	private Allocator(Config config) { }

	internal T* Alloc() { }

	private void* Alloc(int size) { }

	internal static void* AllocAndClear(Allocator allocator, int size) { }

	internal static T* AllocAndClear(Allocator allocator) { }

	internal T* AllocAndClear() { }

	internal void* AllocAndClear(int size) { }

	internal T* AllocAndClearArray(int length) { }

	internal static T* AllocAndClearArray(Allocator allocator, int length) { }

	internal T* AllocArray(int length) { }

	private Ptr AsPtr(void* p) { }

	private void* AsVoid(Ptr ptr) { }

	internal bool CanAllocSize(int size) { }

	public static Allocator Create(Config config) { }

	[Conditional("DEBUG")]
	private void DebugVerifyBucketIntegrity(int index) { }

	public void Dispose() { }

	internal static void Dispose(Allocator allocator) { }

	internal static bool Free(Allocator allocator, ref T* ptr) { }

	internal static bool Free(Allocator allocator, ref T[] ptr) { }

	private void FreeInternal(void* ptr) { }

	internal Config get_Configuration() { }

	private Block GetBlock(int index) { }

	private Block GetBlock(long index) { }

	private int GetBlockBucket(long index) { }

	private Block GetBlockForPointer(void* ptr) { }

	private int GetBlockIndexForPointer(void* ptr) { }

	private byte* GetBlockMemory(long blockIndex) { }

	private byte* GetBlockMemory(ref Block block) { }

	private Bucket GetBucket(int index) { }

	private Bucket GetBucketForBlock(ref Block block) { }

	private BlockList GetBucketList(int index) { }

	internal void GetMemorySnapshot(ref FusionAllocatorMemorySnapshot snapshot) { }

	internal void* GetSegmentRoot(void* ptr) { }

	[Conditional("ENABLE_ALLOCATOR_SENTINELS")]
	private static void InitSegmentSentinels(void* memory, int size) { }

	internal bool IsPointerInHeap(void* p) { }

	public string LogPointerInfo(void* p) { }

	private void* TryAllocateSegmentFromBlock(in Bucket bucket, ref Block block, int size) { }

	internal bool TryGetSegmentRoot(void* ptr, out void* root, out long segmentIndex) { }

	internal bool ValidatePointer(void* ptr, out string error) { }

	[Conditional("ENABLE_ALLOCATOR_SENTINELS")]
	private void ValidateSegmentSentinels(void* memory, int size) { }

	[Conditional("ENABLE_ALLOCATOR_SENTINELS")]
	private void ValidateSegmentSentinels(void* memory, int size, ref string error) { }

	internal int ValidateSentinels() { }

	private static int WordCount(int size) { }

}

