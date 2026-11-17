namespace System.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(SortedListDebugView))]
[DefaultMember("Item")]
public class SortedList : T, T, TKey, T
{
	[DefaultMember("Item")]
	[TypeForwardedFrom("mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	private class KeyList : T, T, T
	{
		private SortedList sortedList; //Field offset: 0x10

		public virtual int Count
		{
			 get { } //Length: 24
		}

		public virtual bool IsFixedSize
		{
			 get { } //Length: 8
		}

		public virtual bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public virtual bool IsSynchronized
		{
			 get { } //Length: 32
		}

		public virtual object Item
		{
			 get { } //Length: 32
			 set { } //Length: 76
		}

		public virtual object SyncRoot
		{
			 get { } //Length: 32
		}

		internal KeyList(SortedList sortedList) { }

		public virtual int Add(object key) { }

		public virtual void Clear() { }

		public virtual bool Contains(object key) { }

		public virtual void CopyTo(Array array, int arrayIndex) { }

		public virtual int get_Count() { }

		public virtual bool get_IsFixedSize() { }

		public virtual bool get_IsReadOnly() { }

		public virtual bool get_IsSynchronized() { }

		public virtual object get_Item(int index) { }

		public virtual object get_SyncRoot() { }

		public virtual IEnumerator GetEnumerator() { }

		public virtual int IndexOf(object key) { }

		public virtual void Insert(int index, object value) { }

		public virtual void Remove(object key) { }

		public virtual void RemoveAt(int index) { }

		public virtual void set_Item(int index, object value) { }

	}

	internal class QueueDebugView
	{

	}

	private class SortedListEnumerator : T, MessageType, T
	{
		private SortedList _sortedList; //Field offset: 0x10
		private object _key; //Field offset: 0x18
		private object _value; //Field offset: 0x20
		private int _index; //Field offset: 0x28
		private int _startIndex; //Field offset: 0x2C
		private int _endIndex; //Field offset: 0x30
		private int _version; //Field offset: 0x34
		private bool _current; //Field offset: 0x38
		private int _getObjectRetType; //Field offset: 0x3C

		public virtual object Current
		{
			 get { } //Length: 244
		}

		public virtual DictionaryEntry Entry
		{
			 get { } //Length: 208
		}

		public virtual object Key
		{
			 get { } //Length: 156
		}

		public virtual object Value
		{
			 get { } //Length: 156
		}

		internal SortedListEnumerator(SortedList sortedList, int index, int count, int getObjRetType) { }

		public object Clone() { }

		public virtual object get_Current() { }

		public virtual DictionaryEntry get_Entry() { }

		public virtual object get_Key() { }

		public virtual object get_Value() { }

		public virtual bool MoveNext() { }

		public virtual void Reset() { }

	}

	[DefaultMember("Item")]
	private class SyncSortedList : SortedList
	{
		private SortedList _list; //Field offset: 0x48
		private object _root; //Field offset: 0x50

		public override int Count
		{
			 get { } //Length: 268
		}

		public override bool IsFixedSize
		{
			 get { } //Length: 32
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 32
		}

		public override bool IsSynchronized
		{
			 get { } //Length: 8
		}

		public override object Item
		{
			 get { } //Length: 280
			 set { } //Length: 276
		}

		public override object SyncRoot
		{
			 get { } //Length: 8
		}

		internal SyncSortedList(SortedList list) { }

		public override void Add(object key, object value) { }

		public override void Clear() { }

		public override object Clone() { }

		public override bool Contains(object key) { }

		public override bool ContainsKey(object key) { }

		public override bool ContainsValue(object key) { }

		public override void CopyTo(Array array, int index) { }

		public override int get_Count() { }

		public override bool get_IsFixedSize() { }

		public override bool get_IsReadOnly() { }

		public override bool get_IsSynchronized() { }

		public override object get_Item(object key) { }

		public override object get_SyncRoot() { }

		public override object GetByIndex(int index) { }

		public override IDictionaryEnumerator GetEnumerator() { }

		public override object GetKey(int index) { }

		public override IList GetKeyList() { }

		public override IList GetValueList() { }

		public override int IndexOfKey(object key) { }

		public override int IndexOfValue(object value) { }

		public override void Remove(object key) { }

		public override void RemoveAt(int index) { }

		public override void set_Item(object key, object value) { }

	}

	[DefaultMember("Item")]
	[TypeForwardedFrom("mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	private class ValueList : T, T, T
	{
		private SortedList sortedList; //Field offset: 0x10

		public virtual int Count
		{
			 get { } //Length: 24
		}

		public virtual bool IsFixedSize
		{
			 get { } //Length: 8
		}

		public virtual bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public virtual bool IsSynchronized
		{
			 get { } //Length: 32
		}

		public virtual object Item
		{
			 get { } //Length: 32
			 set { } //Length: 76
		}

		public virtual object SyncRoot
		{
			 get { } //Length: 32
		}

		internal ValueList(SortedList sortedList) { }

		public virtual int Add(object key) { }

		public virtual void Clear() { }

		public virtual bool Contains(object value) { }

		public virtual void CopyTo(Array array, int arrayIndex) { }

		public virtual int get_Count() { }

		public virtual bool get_IsFixedSize() { }

		public virtual bool get_IsReadOnly() { }

		public virtual bool get_IsSynchronized() { }

		public virtual object get_Item(int index) { }

		public virtual object get_SyncRoot() { }

		public virtual IEnumerator GetEnumerator() { }

		public virtual int IndexOf(object value) { }

		public virtual void Insert(int index, object value) { }

		public virtual void Remove(object value) { }

		public virtual void RemoveAt(int index) { }

		public virtual void set_Item(int index, object value) { }

	}

	private object[] keys; //Field offset: 0x10
	private object[] values; //Field offset: 0x18
	private int _size; //Field offset: 0x20
	private int version; //Field offset: 0x24
	private IComparer comparer; //Field offset: 0x28
	private KeyList keyList; //Field offset: 0x30
	private ValueList valueList; //Field offset: 0x38
	private object _syncRoot; //Field offset: 0x40

	public virtual int Capacity
	{
		 set { } //Length: 532
	}

	public virtual int Count
	{
		 get { } //Length: 8
	}

	public virtual bool IsFixedSize
	{
		 get { } //Length: 8
	}

	public virtual bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public virtual bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public virtual object Item
	{
		 get { } //Length: 80
		 set { } //Length: 296
	}

	public virtual ICollection Keys
	{
		 get { } //Length: 16
	}

	public virtual object SyncRoot
	{
		 get { } //Length: 112
	}

	public virtual ICollection Values
	{
		 get { } //Length: 16
	}

	public SortedList() { }

	public SortedList(int initialCapacity) { }

	public SortedList(IComparer comparer) { }

	public virtual void Add(object key, object value) { }

	public virtual void Clear() { }

	public virtual object Clone() { }

	public virtual bool Contains(object key) { }

	public virtual bool ContainsKey(object key) { }

	public virtual bool ContainsValue(object value) { }

	public virtual void CopyTo(Array array, int arrayIndex) { }

	private void EnsureCapacity(int min) { }

	public virtual int get_Count() { }

	public virtual bool get_IsFixedSize() { }

	public virtual bool get_IsReadOnly() { }

	public virtual bool get_IsSynchronized() { }

	public virtual object get_Item(object key) { }

	public virtual ICollection get_Keys() { }

	public virtual object get_SyncRoot() { }

	public virtual ICollection get_Values() { }

	public virtual object GetByIndex(int index) { }

	public virtual IDictionaryEnumerator GetEnumerator() { }

	public virtual object GetKey(int index) { }

	public virtual IList GetKeyList() { }

	public virtual IList GetValueList() { }

	public virtual int IndexOfKey(object key) { }

	public virtual int IndexOfValue(object value) { }

	private void Init() { }

	private void Insert(int index, object key, object value) { }

	public virtual void Remove(object key) { }

	public virtual void RemoveAt(int index) { }

	public virtual void set_Capacity(int value) { }

	public virtual void set_Item(object key, object value) { }

	public static SortedList Synchronized(SortedList list) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

