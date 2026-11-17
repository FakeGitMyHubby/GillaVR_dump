namespace System.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ArrayListDebugView))]
[DefaultMember("Item")]
public class ArrayList : T, T, T, T
{
	private sealed class ArrayListEnumeratorSimple : T, T
	{
		private static object s_dummyObject; //Field offset: 0x0
		private ArrayList _list; //Field offset: 0x10
		private int _index; //Field offset: 0x18
		private int _version; //Field offset: 0x1C
		private object _currentElement; //Field offset: 0x20
		private bool _isArrayList; //Field offset: 0x28

		public object Current
		{
			 get { } //Length: 204
		}

		private static ArrayListEnumeratorSimple() { }

		internal ArrayListEnumeratorSimple(ArrayList list) { }

		public object Clone() { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private class BitArrayEnumeratorSimple : T, T
	{
		private BitArray bitarray; //Field offset: 0x10
		private int index; //Field offset: 0x18
		private int version; //Field offset: 0x1C
		private bool currentElement; //Field offset: 0x20

		public virtual object Current
		{
			 get { } //Length: 328
		}

		internal BitArrayEnumeratorSimple(BitArray bitarray) { }

		public object Clone() { }

		public virtual object get_Current() { }

		public virtual bool MoveNext() { }

		public void Reset() { }

	}

	[DefaultMember("Item")]
	private class IListWrapper : ArrayList
	{
		private IList _list; //Field offset: 0x28

		public override int Capacity
		{
			 set { } //Length: 144
		}

		public override int Count
		{
			 get { } //Length: 164
		}

		public override bool IsFixedSize
		{
			 get { } //Length: 164
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 164
		}

		public override bool IsSynchronized
		{
			 get { } //Length: 164
		}

		public override object Item
		{
			 get { } //Length: 168
			 set { } //Length: 204
		}

		public override object SyncRoot
		{
			 get { } //Length: 164
		}

		internal IListWrapper(IList list) { }

		public override int Add(object obj) { }

		public override void AddRange(ICollection c) { }

		public override void Clear() { }

		public override object Clone() { }

		public override bool Contains(object obj) { }

		public override void CopyTo(int index, Array array, int arrayIndex, int count) { }

		public override void CopyTo(Array array, int index) { }

		public override int get_Count() { }

		public override bool get_IsFixedSize() { }

		public override bool get_IsReadOnly() { }

		public override bool get_IsSynchronized() { }

		public override object get_Item(int index) { }

		public override object get_SyncRoot() { }

		public override IEnumerator GetEnumerator() { }

		public override int IndexOf(object value) { }

		public override void Insert(int index, object obj) { }

		public override void InsertRange(int index, ICollection c) { }

		public override void Remove(object value) { }

		public override void RemoveAt(int index) { }

		public override void RemoveRange(int index, int count) { }

		public override void set_Capacity(int value) { }

		public override void set_Item(int index, object value) { }

		public override void Sort(int index, int count, IComparer comparer) { }

		public override object[] ToArray() { }

		public override Array ToArray(Type type) { }

	}

	[DefaultMember("Item")]
	private class ReadOnlyArrayList : ArrayList
	{
		private ArrayList _list; //Field offset: 0x28

		public override int Capacity
		{
			 set { } //Length: 76
		}

		public override int Count
		{
			 get { } //Length: 32
		}

		public override bool IsFixedSize
		{
			 get { } //Length: 8
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override bool IsSynchronized
		{
			 get { } //Length: 32
		}

		public override object Item
		{
			 get { } //Length: 32
			 set { } //Length: 76
		}

		public override object SyncRoot
		{
			 get { } //Length: 32
		}

		internal ReadOnlyArrayList(ArrayList l) { }

		public override int Add(object obj) { }

		public override void AddRange(ICollection c) { }

		public override void Clear() { }

		public override object Clone() { }

		public override bool Contains(object obj) { }

		public override void CopyTo(int index, Array array, int arrayIndex, int count) { }

		public override void CopyTo(Array array, int index) { }

		public override int get_Count() { }

		public override bool get_IsFixedSize() { }

		public override bool get_IsReadOnly() { }

		public override bool get_IsSynchronized() { }

		public override object get_Item(int index) { }

		public override object get_SyncRoot() { }

		public override IEnumerator GetEnumerator() { }

		public override int IndexOf(object value) { }

		public override void Insert(int index, object obj) { }

		public override void InsertRange(int index, ICollection c) { }

		public override void Remove(object value) { }

		public override void RemoveAt(int index) { }

		public override void RemoveRange(int index, int count) { }

		public override void set_Capacity(int value) { }

		public override void set_Item(int index, object value) { }

		public override void Sort(int index, int count, IComparer comparer) { }

		public override object[] ToArray() { }

		public override Array ToArray(Type type) { }

	}

	private object[] _items; //Field offset: 0x10
	private int _size; //Field offset: 0x18
	private int _version; //Field offset: 0x1C
	private object _syncRoot; //Field offset: 0x20

	public virtual int Capacity
	{
		 set { } //Length: 300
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
		 get { } //Length: 164
		 set { } //Length: 240
	}

	public virtual object SyncRoot
	{
		 get { } //Length: 112
	}

	public ArrayList() { }

	public ArrayList(int capacity) { }

	public ArrayList(ICollection c) { }

	public static ArrayList Adapter(IList list) { }

	public virtual int Add(object value) { }

	public virtual void AddRange(ICollection c) { }

	public virtual void Clear() { }

	public virtual object Clone() { }

	public virtual bool Contains(object item) { }

	public virtual void CopyTo(int index, Array array, int arrayIndex, int count) { }

	public virtual void CopyTo(Array array, int arrayIndex) { }

	public virtual void CopyTo(Array array) { }

	private void EnsureCapacity(int min) { }

	public virtual int get_Count() { }

	public virtual bool get_IsFixedSize() { }

	public virtual bool get_IsReadOnly() { }

	public virtual bool get_IsSynchronized() { }

	public virtual object get_Item(int index) { }

	public virtual object get_SyncRoot() { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual int IndexOf(object value) { }

	public virtual void Insert(int index, object value) { }

	public virtual void InsertRange(int index, ICollection c) { }

	public static ArrayList ReadOnly(ArrayList list) { }

	public virtual void Remove(object obj) { }

	public virtual void RemoveAt(int index) { }

	public virtual void RemoveRange(int index, int count) { }

	public virtual void set_Capacity(int value) { }

	public virtual void set_Item(int index, object value) { }

	public virtual void Sort(IComparer comparer) { }

	public virtual void Sort(int index, int count, IComparer comparer) { }

	public virtual object[] ToArray() { }

	public virtual Array ToArray(Type type) { }

}

