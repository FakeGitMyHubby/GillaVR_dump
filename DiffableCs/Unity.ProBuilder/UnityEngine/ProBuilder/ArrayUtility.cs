namespace UnityEngine.ProBuilder;

internal static class ArrayUtility
{
	private sealed class <>c__23`1
	{
		public static readonly <>c__23<TValue> <>9; //Field offset: 0x0
		public static Func<TValue, string> <>9__23_0; //Field offset: 0x0

		private static <>c__23`1() { }

		public <>c__23`1() { }

		internal string <ToString>b__23_0(TValue x) { }

	}

	private struct SearchRange
	{
		public int begin; //Field offset: 0x0
		public int end; //Field offset: 0x4

		public SearchRange(int begin, int end) { }

		public int Center() { }

		public override string ToString() { }

		public bool Valid() { }

	}

	public enum Status : int
	{
		Success = null,
		Failure = null,
		Canceled = null,
		NoChange = null,
	}


	public static T[] Add(T[] arr, T val) { }

	public static void AddOrAppend(Dictionary<T, List<T>> dictionary, T key, T value) { }

	public static void AddOrAppendRange(Dictionary<T, List<K>> dictionary, T key, List<K> value) { }

	public static T[] AddRange(T[] arr, T[] val) { }

	public static IEnumerable<int> AllIndexesOf(IList<T> list, Func<T, bool> lambda) { }

	public static T[] Concat(T[] x, T[] y) { }

	public static bool ContainsMatch(T[] a, T[] b, out int index_a, out int index_b) { }

	public static bool ContainsMatch(T[] a, T[] b) { }

	public static IEnumerable<T> DistinctBy(IEnumerable<T> source, Func<T, K> keySelector) { }

	public static T[] Fill(T val, int length) { }

	public static List<T> Fill(Func<int, T> ctor, int length) { }

	public static T[] Fill(int count, Func<int, T> ctor) { }

	public static int IndexOf(List<List<T>> InList, T InValue) { }

	public static int NearestIndexPriorToValue(IList<T> sorted_list, T value) { }

	public static T[] Remove(T[] arr, IEnumerable<T> val) { }

	public static T[] Remove(T[] arr, T val) { }

	public static T[] RemoveAt(IList<T> list, IEnumerable<int> indexes) { }

	public static T[] RemoveAt(T[] arr, int index) { }

	public static T[] SortedRemoveAt(IList<T> list, IList<int> sorted) { }

	public static string ToString(IEnumerable<TKey> arr, string separator = null) { }

	public static string ToString(Dictionary<TSource, TKey> dict) { }

	public static List<TResult> ValuesWithIndexes(List<TResult> arr, IList<int> indexes) { }

	public static T[] ValuesWithIndexes(T[] arr, int[] indexes) { }

}

