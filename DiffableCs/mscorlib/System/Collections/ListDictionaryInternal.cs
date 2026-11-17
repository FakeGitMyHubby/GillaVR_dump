namespace System.Collections;

[DefaultMember("Item")]
internal class ListDictionaryInternal : T, TSource, T
{
	private class NodeEnumerator : TResult, T
	{
		private ListDictionaryInternal list; //Field offset: 0x10
		private DictionaryNode current; //Field offset: 0x18
		private int version; //Field offset: 0x20
		private bool start; //Field offset: 0x24

		public object Current
		{
			 get { } //Length: 100
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 148
		}

		public object Key
		{
			 get { } //Length: 92
		}

		public object Value
		{
			 get { } //Length: 92
		}

		public NodeEnumerator(ListDictionaryInternal list) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private class NodeKeyValueCollection : T, TSource
	{
		protected internal struct EventData
		{
			[CompilerGenerated]
			private nint <DataPointer>k__BackingField; //Field offset: 0x0
			[CompilerGenerated]
			private int <Size>k__BackingField; //Field offset: 0x8
			[CompilerGenerated]
			private int <Reserved>k__BackingField; //Field offset: 0xC

			public nint DataPointer
			{
				[CompilerGenerated]
				 set { } //Length: 8
			}

			internal int Reserved
			{
				[CompilerGenerated]
				 set { } //Length: 8
			}

			public int Size
			{
				[CompilerGenerated]
				 set { } //Length: 8
			}

			[CompilerGenerated]
			public void set_DataPointer(nint value) { }

			[CompilerGenerated]
			internal void set_Reserved(int value) { }

			[CompilerGenerated]
			public void set_Size(int value) { }

		}

		private ListDictionaryInternal list; //Field offset: 0x10
		private bool isKeys; //Field offset: 0x18

		private int System.Collections.ICollection.Count
		{
			 get { } //Length: 56
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 20
		}

		public NodeKeyValueCollection(ListDictionaryInternal list, bool isKeys) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private int System.Collections.ICollection.get_Count() { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private class NodeKeyValueEnumerator : TSource
	{
		private ListDictionaryInternal list; //Field offset: 0x10
		private DictionaryNode current; //Field offset: 0x18
		private int version; //Field offset: 0x20
		private bool isKeys; //Field offset: 0x24
		private bool start; //Field offset: 0x25

		public object Current
		{
			 get { } //Length: 112
		}

		public NodeKeyValueEnumerator(ListDictionaryInternal list, bool isKeys) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private DictionaryNode head; //Field offset: 0x10
	private int version; //Field offset: 0x18
	private int count; //Field offset: 0x1C
	private object _syncRoot; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 8
	}

	public bool IsFixedSize
	{
		 get { } //Length: 8
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public object Item
	{
		 get { } //Length: 180
		 set { } //Length: 384
	}

	public ICollection Keys
	{
		 get { } //Length: 112
	}

	public object SyncRoot
	{
		 get { } //Length: 112
	}

	public ICollection Values
	{
		 get { } //Length: 108
	}

	public ListDictionaryInternal() { }

	public void Add(object key, object value) { }

	public void Clear() { }

	public bool Contains(object key) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsFixedSize() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public object get_Item(object key) { }

	public ICollection get_Keys() { }

	public object get_SyncRoot() { }

	public ICollection get_Values() { }

	public IDictionaryEnumerator GetEnumerator() { }

	public void Remove(object key) { }

	public void set_Item(object key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

