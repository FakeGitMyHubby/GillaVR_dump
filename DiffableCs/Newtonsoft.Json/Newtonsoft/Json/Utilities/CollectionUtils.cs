namespace Newtonsoft.Json.Utilities;

internal static class CollectionUtils
{
	private struct <EncodeAsync>d__13 : KeyValuePair<ulong, ulong>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Base64Encoder <>4__this; //Field offset: 0x20
		public byte[] buffer; //Field offset: 0x28
		public int index; //Field offset: 0x30
		public int count; //Field offset: 0x34
		public CancellationToken cancellationToken; //Field offset: 0x38
		private int <num4>5__2; //Field offset: 0x40
		private int <length>5__3; //Field offset: 0x44
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public static bool AddDistinct(IList<T> list, T value, IEqualityComparer<T> comparer) { }

	public static bool AddDistinct(IList<T> list, T value) { }

	public static void AddRange(IList<TSecond> initial, IEnumerable<TSecond> collection) { }

	public static bool AddRangeDistinct(IList<T> list, IEnumerable<T> values, IEqualityComparer<T> comparer) { }

	public static T[] ArrayEmpty() { }

	public static bool Contains(List<T> list, T value, IEqualityComparer comparer) { }

	public static bool ContainsValue(IEnumerable<T> source, T value, IEqualityComparer<T> comparer) { }

	private static void CopyFromJaggedToMultidimensionalArray(IList values, Array multidimensionalArray, int[] indices) { }

	public static void FastReverse(List<T> list) { }

	private static IList<int> GetDimensions(IList values, int dimensionsCount) { }

	public static int IndexOf(IEnumerable<TSource> collection, Func<TSource, bool> predicate) { }

	public static int IndexOfReference(List<T> list, T item) { }

	public static bool IsDictionaryType(Type type) { }

	public static bool IsNullOrEmpty(ICollection<TFirst> collection) { }

	private static object JaggedArrayGetValue(IList values, int[] indices) { }

	public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType) { }

	public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType, Type constructorArgumentType) { }

	public static Array ToMultidimensionalArray(IList values, Type type, int rank) { }

}

