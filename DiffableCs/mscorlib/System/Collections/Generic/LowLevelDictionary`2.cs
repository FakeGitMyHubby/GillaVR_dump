namespace System.Collections.Generic;

[DefaultMember("Item")]
internal class LowLevelDictionary`2
{
	private sealed class Entry
	{
		public TKey _key; //Field offset: 0x0
		public TValue _value; //Field offset: 0x0
		public Entry<TKey, TValue> _next; //Field offset: 0x0

		public Entry() { }

	}

	public struct Enumerator : T, K, T
	{
		private List<T> _list; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private T _current; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 144
		}

		internal Enumerator(List<T> list) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		private bool MoveNextRare() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private Entry<TKey, TValue>[] _buckets; //Field offset: 0x0
	private int _numEntries; //Field offset: 0x0
	private int _version; //Field offset: 0x0
	private IEqualityComparer<TKey> _comparer; //Field offset: 0x0

	public TKey Item
	{
		 set { } //Length: 124
	}

	public LowLevelDictionary`2() { }

	public LowLevelDictionary`2(int capacity, IEqualityComparer<TKey> comparer) { }

	public void Clear(int capacity = null) { }

	private void ExpandBuckets() { }

	private Entry<TKey, TValue> Find(TKey key) { }

	private int GetBucket(TKey key, int numBuckets = null) { }

	public bool Remove(TKey key) { }

	public void set_Item(TKey key, TValue value) { }

	private Entry<TKey, TValue> UncheckedAdd(TKey key, TValue value) { }

}

