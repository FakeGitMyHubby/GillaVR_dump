namespace System;

[DefaultMember("Item")]
[IsReadOnly]
public struct ArraySegment`1 : T, T, T, T, T, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<char, bool> <>9__34_1; //Field offset: 0x8
		public static Func<char, bool> <>9__34_0; //Field offset: 0x10
		public static Func<char, bool> <>9__35_0; //Field offset: 0x18
		public static Func<char, bool> <>9__37_0; //Field offset: 0x20
		public static Func<char, bool> <>9__38_0; //Field offset: 0x28
		public static Comparison<AdjustmentRule> <>9__161_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal int <CreateLocalUnity>b__161_0(AdjustmentRule rule1, AdjustmentRule rule2) { }

		internal bool <TZif_ParsePosixDate>b__37_0(char c) { }

		internal bool <TZif_ParsePosixName>b__34_0(char c) { }

		internal bool <TZif_ParsePosixName>b__34_1(char c) { }

		internal bool <TZif_ParsePosixOffset>b__35_0(char c) { }

		internal bool <TZif_ParsePosixTime>b__38_0(char c) { }

	}

	[CompilerGenerated]
	private static readonly ArraySegment<T> <Empty>k__BackingField; //Field offset: 0x0
	private readonly T[] _array; //Field offset: 0x0
	private readonly int _offset; //Field offset: 0x0
	private readonly int _count; //Field offset: 0x0

	public T[] Array
	{
		 get { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public static ArraySegment<T> Empty
	{
		[CompilerGenerated]
		 get { } //Length: 92
	}

	public int Offset
	{
		 get { } //Length: 8
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 8
	}

	private T System.Collections.Generic.IList<T>.Item
	{
		 get { } //Length: 196
		 set { } //Length: 208
	}

	private T System.Collections.Generic.IReadOnlyList<T>.Item
	{
		 get { } //Length: 196
	}

	private static ArraySegment`1() { }

	public ArraySegment`1(T[] array) { }

	public ArraySegment`1(T[] array, int offset, int count) { }

	public void CopyTo(T[] destination, int destinationIndex) { }

	public bool Equals(ArraySegment<T> obj) { }

	public override bool Equals(object obj) { }

	public T[] get_Array() { }

	public int get_Count() { }

	[CompilerGenerated]
	public static ArraySegment<T> get_Empty() { }

	public int get_Offset() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public static bool op_Equality(ArraySegment<T> a, ArraySegment<T> b) { }

	public static ArraySegment<T> op_Implicit(T[] array) { }

	public static bool op_Inequality(ArraySegment<T> a, ArraySegment<T> b) { }

	private void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private void System.Collections.Generic.ICollection<T>.Clear() { }

	private bool System.Collections.Generic.ICollection<T>.Contains(T item) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private T System.Collections.Generic.IList<T>.get_Item(int index) { }

	private int System.Collections.Generic.IList<T>.IndexOf(T item) { }

	private void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	private void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	private T System.Collections.Generic.IReadOnlyList<T>.get_Item(int index) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowInvalidOperationIfDefault() { }

}

