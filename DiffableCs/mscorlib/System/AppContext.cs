namespace System;

public static class AppContext
{
	private struct SorterGenericArray
	{
		private Array keys; //Field offset: 0x0
		private Array items; //Field offset: 0x8
		private IComparer comparer; //Field offset: 0x10

		internal SorterGenericArray(Array keys, Array items, IComparer comparer) { }

		private void DownHeap(int i, int n, int lo) { }

		private void Heapsort(int lo, int hi) { }

		private void InsertionSort(int lo, int hi) { }

		private void IntroSort(int lo, int hi, int depthLimit) { }

		private void IntrospectiveSort(int left, int length) { }

		private int PickPivotAndPartition(int lo, int hi) { }

		internal void Sort(int left, int length) { }

		private void Swap(int i, int j) { }

		internal void SwapIfGreaterWithItems(int a, int b) { }

	}

	private static readonly Dictionary<string, SwitchValueState> s_switchMap; //Field offset: 0x0
	private static bool s_defaultsInitialized; //Field offset: 0x8

	private static AppContext() { }

	private static void InitializeDefaultSwitchValues() { }

	public static bool TryGetSwitch(string switchName, out bool isEnabled) { }

}

