namespace System.Collections.Generic;

internal class ArraySortHelper`2
{
	private static readonly ArraySortHelper<T, T> s_defaultArraySortHelper; //Field offset: 0x0

	public static ArraySortHelper<T, T> Default
	{
		 get { } //Length: 92
	}

	private static ArraySortHelper`2() { }

	public ArraySortHelper`2() { }

	private static void DownHeap(T[] keys, T[] values, int i, int n, int lo, IComparer<T> comparer) { }

	public static ArraySortHelper<T, T> get_Default() { }

	private static void Heapsort(T[] keys, T[] values, int lo, int hi, IComparer<T> comparer) { }

	private static void InsertionSort(T[] keys, T[] values, int lo, int hi, IComparer<T> comparer) { }

	private static void IntroSort(T[] keys, T[] values, int lo, int hi, int depthLimit, IComparer<T> comparer) { }

	internal static void IntrospectiveSort(T[] keys, T[] values, int left, int length, IComparer<T> comparer) { }

	private static int PickPivotAndPartition(T[] keys, T[] values, int lo, int hi, IComparer<T> comparer) { }

	public void Sort(T[] keys, T[] values, int index, int length, IComparer<T> comparer) { }

	private static void Swap(T[] keys, T[] values, int i, int j) { }

	private static void SwapIfGreaterWithItems(T[] keys, T[] values, IComparer<T> comparer, int a, int b) { }

}

