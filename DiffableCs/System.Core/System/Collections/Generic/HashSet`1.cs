namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
public class HashSet`1 : IComparable<T>, T, IComparable<T>, T, IComparable<T>, T, IComparable<T>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__44_0(Type i) { }

		internal Type <.cctor>b__44_1(Type i) { }

	}

	internal struct Slot
	{
		internal int hashCode; //Field offset: 0x0
		internal int next; //Field offset: 0x0
		internal T value; //Field offset: 0x0

	}

	private int[] _buckets; //Field offset: 0x0
	private Slot<T>[] _slots; //Field offset: 0x0
	private int _count; //Field offset: 0x0
	private int _lastIndex; //Field offset: 0x0
	private int _freeList; //Field offset: 0x0
	private IEqualityComparer<T> _comparer; //Field offset: 0x0
	private int _version; //Field offset: 0x0
	private SerializationInfo _siInfo; //Field offset: 0x0

	public IEqualityComparer<T> Comparer
	{
		 get { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 8
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 8
	}

	public HashSet`1() { }

	public HashSet`1(IEqualityComparer<T> comparer) { }

	public HashSet`1(int capacity) { }

	public HashSet`1(IEnumerable<T> collection) { }

	public HashSet`1(IEnumerable<T> collection, IEqualityComparer<T> comparer) { }

	protected HashSet`1(SerializationInfo info, StreamingContext context) { }

	public HashSet`1(int capacity, IEqualityComparer<T> comparer) { }

	public bool Add(T item) { }

	private bool AddIfNotPresent(T value) { }

	private void AddValue(int index, int hashCode, T value) { }

	private static bool AreEqualityComparersEqual(HashSet<T> set1, HashSet<T> set2) { }

	public void Clear() { }

	public bool Contains(T item) { }

	private void CopyFrom(HashSet<T> source) { }

	public void CopyTo(T[] array, int arrayIndex, int count) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public void CopyTo(T[] array) { }

	public void ExceptWith(IEnumerable<T> other) { }

	public IEqualityComparer<T> get_Comparer() { }

	public int get_Count() { }

	public Enumerator<T> GetEnumerator() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private void IncreaseCapacity() { }

	private int Initialize(int capacity) { }

	private int InternalGetHashCode(T item) { }

	public virtual void OnDeserialization(object sender) { }

	public bool Remove(T item) { }

	public int RemoveWhere(Predicate<T> match) { }

	private void SetCapacity(int newSize) { }

	private void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public void TrimExcess() { }

	public void UnionWith(IEnumerable<T> other) { }

}

