namespace UnityEngine.UIElements.Unmanaged;

[DefaultMember("Item")]
[IsReadOnly]
internal struct UnmanagedRefCountedList`1
{
	private struct Data
	{
		public int Capacity; //Field offset: 0x0
		public int NextFreeIndex; //Field offset: 0x4
		public int ComponentCount; //Field offset: 0x8
		[NativeDisableUnsafePtrRestriction]
		public int* Versions; //Field offset: 0x10
		[NativeDisableUnsafePtrRestriction]
		public ComponentDataStore* Components; //Field offset: 0x18

	}

	private struct Data
	{
		public int Size; //Field offset: 0x0
		public int RefCount; //Field offset: 0x0
		public T Items; //Field offset: 0x0

	}

	private static readonly MemoryLabel k_MemoryLabel; //Field offset: 0x0
	private static readonly int k_SizeOfData; //Field offset: 0x0
	private static readonly int k_SizeOfT; //Field offset: 0x0
	private readonly Data<T>* m_Data; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 24
	}

	public static UnmanagedRefCountedList<T> Empty
	{
		 get { } //Length: 8
	}

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public T Item
	{
		 get { } //Length: 28
	}

	internal int UnsafeCount
	{
		 get { } //Length: 24
	}

	internal int UnsafeRefCount
	{
		 get { } //Length: 24
	}

	private static UnmanagedRefCountedList`1() { }

	internal UnmanagedRefCountedList`1(int size) { }

	public void CopyTo(ref List<TOther> other, Func<T, TOther> convert) { }

	public override bool Equals(object obj) { }

	public bool Equals(UnmanagedRefCountedList<T> other) { }

	public int get_Count() { }

	public static UnmanagedRefCountedList<T> get_Empty() { }

	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	internal int get_UnsafeCount() { }

	internal int get_UnsafeRefCount() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public static bool op_Equality(UnmanagedRefCountedList<T> a, UnmanagedRefCountedList<T> b) { }

	public static ReadOnlySpan<T> op_Implicit(UnmanagedRefCountedList<T> v) { }

	public static bool op_Inequality(UnmanagedRefCountedList<T> a, UnmanagedRefCountedList<T> b) { }

	public List<TOther> ToList(Func<T, TOther> convert) { }

	public ReadOnlySpan<T> ToReadOnlySpan() { }

	internal void UnsafeRelease() { }

}

