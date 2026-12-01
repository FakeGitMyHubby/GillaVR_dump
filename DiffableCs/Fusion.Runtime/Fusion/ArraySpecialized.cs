namespace Fusion;

internal static class ArraySpecialized
{
	private const int IntrosortSizeThreshold = null; //Field offset: 0x0

	private static int Compare(SimulationInput x, SimulationInput y) { }

	private static int Compare(int x, int y) { }

	private static void DownHeap(int[] array, int i, int n, int lo) { }

	private static void DownHeap(SimulationInput[] array, int i, int n, int lo) { }

	private static int FloorLog2(int n) { }

	private static void Heapsort(int[] array, int lo, int hi) { }

	private static void Heapsort(SimulationInput[] array, int lo, int hi) { }

	private static void InsertionSort(int[] array, int lo, int hi) { }

	private static void InsertionSort(SimulationInput[] array, int lo, int hi) { }

	private static void IntroSort(int[] array, int lo, int hi, int depthLimit) { }

	private static void IntroSort(SimulationInput[] array, int lo, int hi, int depthLimit) { }

	private static int PickPivotAndPartition(int[] array, int lo, int hi) { }

	private static int PickPivotAndPartition(SimulationInput[] array, int lo, int hi) { }

	public static void Sort(int[] array, int index, int length) { }

	public static void Sort(SimulationInput[] array, int index, int length) { }

	private static void Swap(TCast[] a, int i, int j) { }

	private static void SwapIfGreater(SimulationInput[] array, int a, int b) { }

	private static void SwapIfGreater(int[] array, int a, int b) { }

}

