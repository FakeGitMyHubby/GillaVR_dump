namespace UnityEngine.Rendering;

[Extension]
internal static class ParallelSortExtensions
{
	private struct FreeBitsChunk
	{
		public readonly int chunk; //Field offset: 0x0
		public uint freeBits; //Field offset: 0x4

		public FreeBitsChunk(int chunk, uint freeBits) { }

	}

	internal enum ParallelSortValueType : int
	{
		Int = null,
		ULong = null,
	}

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal struct RadixSortBatchPrefixSumJob`1 : T
	{
		[ReadOnly]
		public int radix; //Field offset: 0x0
		[ReadOnly]
		public int jobsCount; //Field offset: 0x0
		[ReadOnly]
		public int signBitRadixIndex; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		[ReadOnly]
		public NativeArray<T> array; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		public NativeArray<int> counter; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		public NativeArray<int> indicesSum; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		public NativeArray<int> buckets; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		public NativeArray<int> indices; //Field offset: 0x0

		private static int AtomicIncrement(NativeArray<int> counter) { }

		public void Execute(int index) { }

		private int JobIndexPrefixSum(int sum, int i) { }

	}

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal struct RadixSortBucketCountJob`1 : IEnumerable<T>
	{
		[ReadOnly]
		public int radix; //Field offset: 0x0
		[ReadOnly]
		public int batchSize; //Field offset: 0x0
		[ReadOnly]
		public ParallelSortValueType valueType; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		[ReadOnly]
		public NativeArray<T> array; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		public NativeArray<int> buckets; //Field offset: 0x0

		public void Execute(int index) { }

	}

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal struct RadixSortPrefixSumJob : IEnumerable<T>
	{
		[ReadOnly]
		public int jobsCount; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		public NativeArray<int> indicesSum; //Field offset: 0x8
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		public NativeArray<int> indices; //Field offset: 0x18

		public void Execute(int index) { }

	}

	internal const int kMinRadixSortArraySize = null; //Field offset: 0x0
	private const int kMinRadixSortBatchSize = null; //Field offset: 0x0

	private static int GetBucketIndex(int value, int radix) { }

	private static int GetBucketIndex(ulong value, int radix) { }

	[Extension]
	internal static JobHandle ParallelSort(NativeArray<T> array) { }

	private static void Swap(ref NativeArray<T> a, ref NativeArray<T> b) { }

}

