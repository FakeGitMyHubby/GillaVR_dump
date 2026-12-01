namespace UnityEngine.Rendering;

public static class DynamicArrayExtensions
{

	private static int Partition(Span<T> data, int left, int right) { }

	private static int Partition(Span<T> data, int left, int right, SortComparer<T> comparer) { }

	private static void QuickSort(Span<T> data, int left, int right) { }

	private static void QuickSort(Span<T> data, int left, int right, SortComparer<T> comparer) { }

	public static void QuickSort(DynamicArray<T> array) { }

	public static void QuickSort(DynamicArray<T> array, SortComparer<T> comparer) { }

}

