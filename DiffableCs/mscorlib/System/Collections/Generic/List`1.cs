namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
[DefaultMember("Item")]
public class List`1 : K, T, K, T, T, T, T, T
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView`2))]
	public sealed class ValueCollection : T, T, T, T, T
	{
		public struct Enumerator : TValue, T, TValue
		{
			private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0
			private int _index; //Field offset: 0x0
			private int _version; //Field offset: 0x0
			private TKey _currentKey; //Field offset: 0x0

			public TKey Current
			{
				 get { } //Length: 12
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 120
			}

			internal Enumerator(Dictionary<TKey, TValue> dictionary) { }

			public void Dispose() { }

			public TKey get_Current() { }

			public bool MoveNext() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

		}

		private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 32
		}

		private bool System.Collections.Generic.ICollection<TValue>.IsReadOnly
		{
			 get { } //Length: 8
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 164
		}

		public ValueCollection(Dictionary<TKey, TValue> dictionary) { }

		public void CopyTo(TValue[] array, int index) { }

		public int get_Count() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		private void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

		private void System.Collections.Generic.ICollection<TValue>.Clear() { }

		private bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

		private bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

		private IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private static readonly T[] s_emptyArray; //Field offset: 0x0
	private T[] _items; //Field offset: 0x0
	private int _size; //Field offset: 0x0
	private int _version; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 24
		 set { } //Length: 232
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public T Item
	{
		 get { } //Length: 96
		 set { } //Length: 120
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 8
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 112
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 8
	}

	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 8
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 52
		 set { } //Length: 360
	}

	private static List`1() { }

	public List`1(IEnumerable<T> collection) { }

	public List`1() { }

	public List`1(int capacity) { }

	public void Add(T item) { }

	private void AddEnumerable(IEnumerable<T> enumerable) { }

	public void AddRange(IEnumerable<T> collection) { }

	private void AddWithResize(T item) { }

	public ReadOnlyCollection<T> AsReadOnly() { }

	public int BinarySearch(T item, IComparer<T> comparer) { }

	public int BinarySearch(T item) { }

	public int BinarySearch(int index, int count, T item, IComparer<T> comparer) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public List<TOutput> ConvertAll(Converter<T, TOutput> converter) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public void CopyTo(T[] array) { }

	private void EnsureCapacity(int min) { }

	public bool Exists(Predicate<T> match) { }

	public T Find(Predicate<T> match) { }

	public List<T> FindAll(Predicate<T> match) { }

	public int FindIndex(Predicate<T> match) { }

	public int FindIndex(int startIndex, int count, Predicate<T> match) { }

	public int FindIndex(int startIndex, Predicate<T> match) { }

	public void ForEach(Action<T> action) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public T get_Item(int index) { }

	public Enumerator<T> GetEnumerator() { }

	public List<T> GetRange(int index, int count) { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	public void InsertRange(int index, IEnumerable<T> collection) { }

	private static bool IsCompatibleObject(object value) { }

	public bool Remove(T item) { }

	public int RemoveAll(Predicate<T> match) { }

	public void RemoveAt(int index) { }

	public void RemoveRange(int index, int count) { }

	public void Reverse() { }

	public void Reverse(int index, int count) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, T value) { }

	public void Sort(Comparison<T> comparison) { }

	public void Sort() { }

	public void Sort(IComparer<T> comparer) { }

	public void Sort(int index, int count, IComparer<T> comparer) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object item) { }

	private bool System.Collections.IList.Contains(object item) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object item) { }

	private void System.Collections.IList.Insert(int index, object item) { }

	private void System.Collections.IList.Remove(object item) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

	public T[] ToArray() { }

	public void TrimExcess() { }

	public bool TrueForAll(Predicate<T> match) { }

}

