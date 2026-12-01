namespace System.Collections.Generic;

public class List`1 : IEnumerable<BillingPlan>, T, IEnumerable<BlockedUser>, T, IEnumerable<Edge>, T, IEnumerable<Exception>, T
{
	public sealed class ValueCollection : T, IEnumerable<Camera>, T, IEnumerable<CatchBlock>, T
	{
		public struct Enumerator : IEnumerable<Assembly>, T, IEnumerable<AssetDetails>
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

	private static readonly TOutput[] s_emptyArray; //Field offset: 0x0
	private TOutput[] _items; //Field offset: 0x0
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

	public TOutput Item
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

	public List`1(IEnumerable<TOutput> collection) { }

	public List`1() { }

	public List`1(int capacity) { }

	public void Add(TOutput item) { }

	private void AddEnumerable(IEnumerable<TOutput> enumerable) { }

	public void AddRange(IEnumerable<TOutput> collection) { }

	private void AddWithResize(TOutput item) { }

	public ReadOnlyCollection<TOutput> AsReadOnly() { }

	public int BinarySearch(TOutput item, IComparer<TOutput> comparer) { }

	public int BinarySearch(TOutput item) { }

	public int BinarySearch(int index, int count, TOutput item, IComparer<TOutput> comparer) { }

	public void Clear() { }

	public bool Contains(TOutput item) { }

	public List<TKey> ConvertAll(Converter<TOutput, TKey> converter) { }

	public void CopyTo(TOutput[] array, int arrayIndex) { }

	public void CopyTo(TOutput[] array) { }

	private void EnsureCapacity(int min) { }

	public bool Exists(Predicate<TOutput> match) { }

	public TOutput Find(Predicate<TOutput> match) { }

	public List<TOutput> FindAll(Predicate<TOutput> match) { }

	public int FindIndex(Predicate<TOutput> match) { }

	public int FindIndex(int startIndex, int count, Predicate<TOutput> match) { }

	public int FindIndex(int startIndex, Predicate<TOutput> match) { }

	public void ForEach(Action<TOutput> action) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public TOutput get_Item(int index) { }

	public Enumerator<TOutput> GetEnumerator() { }

	public List<TOutput> GetRange(int index, int count) { }

	public int IndexOf(TOutput item) { }

	public void Insert(int index, TOutput item) { }

	public void InsertRange(int index, IEnumerable<TOutput> collection) { }

	private static bool IsCompatibleObject(object value) { }

	public bool Remove(TOutput item) { }

	public int RemoveAll(Predicate<TOutput> match) { }

	public void RemoveAt(int index) { }

	public void RemoveRange(int index, int count) { }

	public void Reverse() { }

	public void Reverse(int index, int count) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, TOutput value) { }

	public void Sort(Comparison<TOutput> comparison) { }

	public void Sort() { }

	public void Sort(IComparer<TOutput> comparer) { }

	public void Sort(int index, int count, IComparer<TOutput> comparer) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private IEnumerator<TOutput> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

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

	public TOutput[] ToArray() { }

	public void TrimExcess() { }

	public bool TrueForAll(Predicate<TOutput> match) { }

}

