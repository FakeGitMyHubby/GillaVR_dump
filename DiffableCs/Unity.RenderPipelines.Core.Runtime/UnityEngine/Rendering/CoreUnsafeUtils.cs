namespace UnityEngine.Rendering;

[Extension]
public static class CoreUnsafeUtils
{
	internal struct DefaultKeyGetter`1 : T7
	{

		public T Get(ref T v) { }

	}

	public struct FixedBufferStringQueue
	{
		private byte* m_ReadCursor; //Field offset: 0x0
		private byte* m_WriteCursor; //Field offset: 0x8
		private readonly byte* m_BufferEnd; //Field offset: 0x10
		private readonly byte* m_BufferStart; //Field offset: 0x18
		private readonly int m_BufferLength; //Field offset: 0x20
		[CompilerGenerated]
		private int <Count>k__BackingField; //Field offset: 0x24

		public int Count
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public FixedBufferStringQueue(byte* ptr, int length) { }

		public void Clear() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_Count() { }

		[CompilerGenerated]
		private void set_Count(int value) { }

		public bool TryPop(out string v) { }

		public bool TryPush(string v) { }

	}

	public interface IKeyGetter`2
	{

		public TKey Get(ref TValue v) { }

	}

	private struct Item
	{
		public ContextItem storage; //Field offset: 0x0
		public bool isSet; //Field offset: 0x8

	}

	internal struct UintKeyGetter : T
	{

		public uint Get(ref uint v) { }

	}


	private static void CalculateRadixParams(int radixBits, out int bitStates) { }

	private static void CalculateRadixSortSupportArrays(int bitStates, int arrayLength, uint* supportArray, out uint* bucketIndices, out uint* bucketSizes, out uint* bucketPrefix, out uint* arrayOutput) { }

	private static int CalculateRadixSupportSize(int bitStates, int arrayLength) { }

	public static void CombineHashes(int count, Hash128* hashes, Hash128* outHash) { }

	public static void CombineHashes(int count, void* hashes, Hash128* outHash) { }

	public static int CompareHashes(int oldHashCount, Hash128* oldHashes, int newHashCount, Hash128* newHashes, int* addIndices, int* removeIndices, out int addCount, out int remCount) { }

	public static int CompareHashes(int oldHashCount, void* oldHashes, int newHashCount, void* newHashes, int* addIndices, int* removeIndices, out int addCount, out int remCount) { }

	[Extension]
	public static void CopyTo(List<T> list, void* dest, int count) { }

	[Extension]
	public static void CopyTo(T[] list, void* dest, int count) { }

	public static bool HaveDuplicates(int[] arr) { }

	public static int IndexOf(void* data, int count, T v) { }

	public static void InsertionSort(NativeArray<uint> arr, int sortSize) { }

	private static void InsertionSort(uint* arr, int length) { }

	public static void InsertionSort(uint[] arr, int sortSize) { }

	public static void MergeSort(NativeArray<uint> arr, int sortSize, ref NativeArray<uint> supportArray) { }

	public static void MergeSort(uint[] arr, int sortSize, ref uint[] supportArray) { }

	private static void MergeSort(uint* array, uint* support, int length) { }

	private static int Partition(void* data, int left, int right) { }

	public static void QuickSort(uint[] arr, int left, int right) { }

	public static void QuickSort(ulong[] arr, int left, int right) { }

	public static void QuickSort(int count, void* data) { }

	public static void QuickSort(int count, void* data) { }

	public static void QuickSort(void* data, int left, int right) { }

	private static void RadixSort(uint* array, uint* support, int radixBits, int bitStates, int length) { }

	public static void RadixSort(NativeArray<uint> array, int sortSize, ref NativeArray<uint> supportArray, int radixBits = null) { }

	public static void RadixSort(uint[] arr, int sortSize, ref uint[] supportArray, int radixBits = null) { }

}

