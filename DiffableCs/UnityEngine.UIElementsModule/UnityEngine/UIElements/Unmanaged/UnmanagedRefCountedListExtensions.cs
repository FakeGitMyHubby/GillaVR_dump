namespace UnityEngine.UIElements.Unmanaged;

internal static class UnmanagedRefCountedListExtensions
{
	public struct Enumerator : IEnumerator<KeyValue<K, V>>, T, IEnumerator<KeyValue<TKey, TValue>>
	{
		private readonly Data<TOther>* m_Data; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public TOther Current
		{
			 get { } //Length: 32
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 116
		}

		public Enumerator(UnmanagedRefCountedList<TOther> list) { }

		public void Dispose() { }

		public TOther get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}


	public static void Clear(ref UnmanagedRefCountedList<T> self) { }

	public static void CopyFrom(ref UnmanagedRefCountedList<T> self, UnmanagedRefCountedList<T> other) { }

	public static void CopyFrom(ref UnmanagedRefCountedList<T> self, List<T> other) { }

	public static void CopyFrom(ref UnmanagedRefCountedList<T> self, List<T> other, Func<T, T> convert) { }

	public static void CopyFrom(ref UnmanagedRefCountedList<T> self, ReadOnlySpan<T> other) { }

	public static void CopyFrom(ref UnmanagedRefCountedList<StylePropertyId> self, List<StylePropertyName> other) { }

	public static void CopyFrom(ref UnmanagedRefCountedList<UnmanagedFilterFunction> self, List<FilterFunction> other) { }

	public static void CopyFrom(ref UnmanagedRefCountedList<UnmanagedMaterialPropertyValue> self, List<MaterialPropertyValue> other) { }

	public static void CopyTo(UnmanagedRefCountedList<UnmanagedFilterFunction> self, ref List<FilterFunction> other) { }

	private static void PrepareWrite(ref UnmanagedRefCountedList<T> self, int count) { }

	public static List<StylePropertyName> ToManaged(UnmanagedRefCountedList<StylePropertyId> self) { }

	public static List<FilterFunction> ToManaged(UnmanagedRefCountedList<UnmanagedFilterFunction> self) { }

}

