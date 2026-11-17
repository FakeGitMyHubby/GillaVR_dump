namespace System.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(QueueDebugView))]
public class Queue : TOutputType, T, T
{
	private class DictionaryNode
	{
		public object key; //Field offset: 0x10
		public object value; //Field offset: 0x18
		public DictionaryNode next; //Field offset: 0x20

		public DictionaryNode() { }

	}

	private class QueueEnumerator : TSource, T
	{
		private Queue _q; //Field offset: 0x10
		private int _index; //Field offset: 0x18
		private int _version; //Field offset: 0x1C
		private object _currentElement; //Field offset: 0x20

		public virtual object Current
		{
			 get { } //Length: 144
		}

		internal QueueEnumerator(Queue q) { }

		public object Clone() { }

		public virtual object get_Current() { }

		public virtual bool MoveNext() { }

		public virtual void Reset() { }

	}

	private object[] _array; //Field offset: 0x10
	private int _head; //Field offset: 0x18
	private int _tail; //Field offset: 0x1C
	private int _size; //Field offset: 0x20
	private int _growFactor; //Field offset: 0x24
	private int _version; //Field offset: 0x28
	private object _syncRoot; //Field offset: 0x30

	public virtual int Count
	{
		 get { } //Length: 8
	}

	public virtual bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public virtual object SyncRoot
	{
		 get { } //Length: 116
	}

	public Queue() { }

	public Queue(int capacity) { }

	public Queue(int capacity, float growFactor) { }

	public Queue(ICollection col) { }

	public virtual object Clone() { }

	public virtual void CopyTo(Array array, int index) { }

	public virtual object Dequeue() { }

	public virtual void Enqueue(object obj) { }

	public virtual int get_Count() { }

	public virtual bool get_IsSynchronized() { }

	public virtual object get_SyncRoot() { }

	internal object GetElement(int i) { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual object Peek() { }

	private void SetCapacity(int capacity) { }

}

