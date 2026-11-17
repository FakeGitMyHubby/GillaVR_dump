namespace UnityEngine.UIElements.Unmanaged;

[Extension]
internal static class UnmanagedRefCountedListExtensions
{
	public struct Enumerator : TValue, T, T2
	{
		private readonly Data<T>* m_Data; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 32
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 116
		}

		public Enumerator(UnmanagedRefCountedList<T> list) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}


	[Extension]
	public static void Clear(ref UnmanagedRefCountedList<T> self) { }

	[Extension]
	public static void CopyFrom(ref UnmanagedRefCountedList<T> self, UnmanagedRefCountedList<T> other) { }

	[Extension]
	public static void CopyFrom(ref UnmanagedRefCountedList<T> self, List<T> other) { }

	[Extension]
	public static void CopyFrom(ref UnmanagedRefCountedList<T> self, List<TOther> other, Func<TOther, T> convert) { }

	[Extension]
	public static void CopyFrom(ref UnmanagedRefCountedList<T> self, ReadOnlySpan<T> other) { }

	[Extension]
	public static void CopyFrom(ref UnmanagedRefCountedList<StylePropertyId> self, List<StylePropertyName> other) { }

	[Extension]
	public static void CopyFrom(ref UnmanagedRefCountedList<UnmanagedFilterFunction> self, List<FilterFunction> other) { }

	[Extension]
	public static void CopyFrom(ref UnmanagedRefCountedList<UnmanagedMaterialPropertyValue> self, List<MaterialPropertyValue> other) { }

	[Extension]
	public static void CopyTo(UnmanagedRefCountedList<UnmanagedFilterFunction> self, ref List<FilterFunction> other) { }

	[Extension]
	private static void PrepareWrite(ref UnmanagedRefCountedList<T> self, int count) { }

	[Extension]
	public static List<StylePropertyName> ToManaged(UnmanagedRefCountedList<StylePropertyId> self) { }

	[Extension]
	public static List<FilterFunction> ToManaged(UnmanagedRefCountedList<UnmanagedFilterFunction> self) { }

}

