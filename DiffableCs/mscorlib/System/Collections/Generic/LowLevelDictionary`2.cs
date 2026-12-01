namespace System.Collections.Generic;

internal class LowLevelDictionary`2
{
	private sealed class Entry
	{
		public T _key; //Field offset: 0x0
		public T _value; //Field offset: 0x0
		public Entry<T, T> _next; //Field offset: 0x0

		public Entry() { }

	}

	public struct Enumerator : T, IEnumerable<EdgeLookup>, T
	{
		private List<TValue> _list; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private TValue _current; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 144
		}

		internal Enumerator(List<TValue> list) { }

		public void Dispose() { }

		public TValue get_Current() { }

		public bool MoveNext() { }

		private bool MoveNextRare() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private Entry<TValue, T>[] _buckets; //Field offset: 0x0
	private int _numEntries; //Field offset: 0x0
	private int _version; //Field offset: 0x0
	private IEqualityComparer<TValue> _comparer; //Field offset: 0x0

	public TValue Item
	{
		 set { } //Length: 124
	}

	public LowLevelDictionary`2() { }

	public LowLevelDictionary`2(int capacity, IEqualityComparer<TValue> comparer) { }

	public void Clear(int capacity = null) { }

	private void ExpandBuckets() { }

	private Entry<TValue, T> Find(TValue key) { }

	private int GetBucket(TValue key, int numBuckets = null) { }

	public bool Remove(TValue key) { }

	public void set_Item(TValue key, T value) { }

	private Entry<TValue, T> UncheckedAdd(TValue key, T value) { }

}

