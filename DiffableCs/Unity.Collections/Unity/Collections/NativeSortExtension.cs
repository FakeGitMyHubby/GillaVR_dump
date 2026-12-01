namespace Unity.Collections;

public static class NativeSortExtension
{
	public struct DefaultComparer`1 : T
	{

		public int Compare(T x, T y) { }

	}

	public struct ReadOnly
	{
		private readonly void* m_Data; //Field offset: 0x0

		public T Value
		{
			 get { } //Length: 16
		}

		internal ReadOnly(void* data) { }

		public T get_Value() { }

	}

	private const int k_IntrosortSizeThreshold = null; //Field offset: 0x0

	public static int BinarySearch(T* ptr, int length, T value) { }

	public static int BinarySearch(T* ptr, int length, T value, T comp) { }

	public static int BinarySearch(NativeArray<T> array, T value) { }

	public static int BinarySearch(NativeArray<U> container, U value, T comp) { }

	public static int BinarySearch(ReadOnly<T> container, T value) { }

	public static int BinarySearch(ReadOnly<U> container, U value, T comp) { }

	public static int BinarySearch(NativeList<T> container, T value) { }

	public static int BinarySearch(NativeList<U> container, U value, T comp) { }

	public static int BinarySearch(UnsafeList<T> container, T value) { }

	public static int BinarySearch(UnsafeList<U> container, U value, T comp) { }

	public static int BinarySearch(ReadOnlySpan<T> roSpan, T value) { }

	public static int BinarySearch(ReadOnlySpan<U> roSpan, U value, T comp) { }

	public static int BinarySearch(NativeSlice<T> container, T value) { }

	public static int BinarySearch(NativeSlice<U> container, U value, T comp) { }

	private static void CheckComparer(U* array, int length, T comp) { }

	private static void CheckStrideMatchesSize(int stride) { }

	private static void Heapify(void* array, int i, int n, int lo, U comp) { }

	private static void HeapifyStruct(void* array, int i, int n, in int lo, U comp) { }

	private static void HeapSort(void* array, int lo, int hi, U comp) { }

	private static void HeapSortStruct(void* array, in int lo, in int hi, U comp) { }

	private static void InsertionSort(void* array, int lo, int hi, U comp) { }

	private static void InsertionSortStruct(void* array, in int lo, in int hi, U comp) { }

	internal static void IntroSort(void* array, int length, U comp) { }

	internal static void IntroSort_R(void* array, int lo, int hi, int depth, U comp) { }

	private static void IntroSortStruct(void* array, int length, U comp) { }

	private static void IntroSortStruct_R(void* array, in int lo, in int _hi, int depth, U comp) { }

	private static int Partition(void* array, int lo, int hi, U comp) { }

	private static int PartitionStruct(void* array, in int lo, in int hi, U comp) { }

	public static void Sort(UnsafeList<T> container) { }

	public static void Sort(T* ptr, int length) { }

	public static void Sort(UnsafeList<U> container, T comp) { }

	public static void Sort(U* ptr, int length, T comp) { }

	public static void Sort(NativeList<U> container, T comp) { }

	public static void Sort(NativeList<T> container) { }

	public static void Sort(NativeArray<U> container, T comp) { }

	public static void Sort(NativeArray<T> container) { }

	public static void Sort(Span<U> span, T comp) { }

	public static void Sort(Span<T> span) { }

	public static void Sort(NativeSlice<T> container) { }

	public static void Sort(NativeSlice<U> container, T comp) { }

	public static void SortIndices(Span<int> indices, ReadOnlySpan<T> values) { }

	public static void SortIndices(Span<int> indices, ReadOnlySpan<T> values, U comp) { }

	public static SortJob<U, T> SortJob(NativeSlice<U> container, T comp) { }

	public static SortJob<T, DefaultComparer<T>> SortJob(T* ptr, int length) { }

	public static SortJob<U, T> SortJob(U* ptr, int length, T comp) { }

	public static SortJob<T, DefaultComparer<T>> SortJob(Span<T> span) { }

	public static SortJob<U, T> SortJob(Span<U> span, T comp) { }

	public static SortJob<T, DefaultComparer<T>> SortJob(NativeArray<T> container) { }

	public static SortJob<T, DefaultComparer<T>> SortJob(NativeSlice<T> container) { }

	public static SortJob<U, T> SortJob(NativeArray<U> container, T comp) { }

	public static SortJob<U, DefaultComparer<U>> SortJob(NativeList<U> container) { }

	public static SortJob<T, T> SortJob(NativeList<T> container, T comp) { }

	public static SortJob<T, DefaultComparer<T>> SortJob(UnsafeList<T> container) { }

	public static SortJob<U, T> SortJob(UnsafeList<U> container, T comp) { }

	public static SortJobDefer<T, DefaultComparer<T>> SortJobDefer(NativeList<T> container) { }

	public static SortJobDefer<U, T> SortJobDefer(NativeList<U> container, T comp) { }

	private static void Swap(void* array, int lhs, int rhs) { }

	private static void SwapIfGreaterWithItems(void* array, int lhs, int rhs, T comp) { }

	private static void SwapIfGreaterWithItemsStruct(void* array, int lhs, int rhs, T comp) { }

	private static void SwapStruct(void* array, int lhs, int rhs) { }

}

