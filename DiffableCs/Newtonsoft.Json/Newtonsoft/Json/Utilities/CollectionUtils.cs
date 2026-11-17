namespace Newtonsoft.Json.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class CollectionUtils
{
	[CompilerGenerated]
	private struct <EncodeAsync>d__13 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Base64Encoder <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public byte[] buffer; //Field offset: 0x28
		public int index; //Field offset: 0x30
		public int count; //Field offset: 0x34
		public CancellationToken cancellationToken; //Field offset: 0x38
		private int <num4>5__2; //Field offset: 0x40
		private int <length>5__3; //Field offset: 0x44
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[Extension]
	public static bool AddDistinct(IList<T> list, T value, IEqualityComparer<T> comparer) { }

	[Extension]
	public static bool AddDistinct(IList<T> list, T value) { }

	[Extension]
	public static void AddRange(IList<T> initial, IEnumerable<T> collection) { }

	[Extension]
	public static bool AddRangeDistinct(IList<T> list, IEnumerable<T> values, IEqualityComparer<T> comparer) { }

	public static T[] ArrayEmpty() { }

	[Extension]
	public static bool Contains(List<T> list, T value, IEqualityComparer comparer) { }

	[Extension]
	public static bool ContainsValue(IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer) { }

	private static void CopyFromJaggedToMultidimensionalArray(IList values, Array multidimensionalArray, int[] indices) { }

	[Extension]
	public static void FastReverse(List<T> list) { }

	private static IList<int> GetDimensions(IList values, int dimensionsCount) { }

	[Extension]
	public static int IndexOf(IEnumerable<T> collection, Func<T, bool> predicate) { }

	[Extension]
	public static int IndexOfReference(List<T> list, T item) { }

	public static bool IsDictionaryType(Type type) { }

	public static bool IsNullOrEmpty(ICollection<T> collection) { }

	private static object JaggedArrayGetValue(IList values, int[] indices) { }

	public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType) { }

	public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType, Type constructorArgumentType) { }

	public static Array ToMultidimensionalArray(IList values, Type type, int rank) { }

}

