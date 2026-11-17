namespace System.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(StackDebugView))]
public class Stack : TResult, T, T
{
	internal class SortedListDebugView
	{

	}

	private class StackEnumerator : TResult, T
	{
		private Stack _stack; //Field offset: 0x10
		private int _index; //Field offset: 0x18
		private int _version; //Field offset: 0x1C
		private object _currentElement; //Field offset: 0x20

		public virtual object Current
		{
			 get { } //Length: 140
		}

		internal StackEnumerator(Stack stack) { }

		public object Clone() { }

		public virtual object get_Current() { }

		public virtual bool MoveNext() { }

		public virtual void Reset() { }

	}

	private object[] _array; //Field offset: 0x10
	private int _size; //Field offset: 0x18
	private int _version; //Field offset: 0x1C
	private object _syncRoot; //Field offset: 0x20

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
		 get { } //Length: 112
	}

	public Stack() { }

	public Stack(int initialCapacity) { }

	public virtual void Clear() { }

	public virtual object Clone() { }

	public virtual void CopyTo(Array array, int index) { }

	public virtual int get_Count() { }

	public virtual bool get_IsSynchronized() { }

	public virtual object get_SyncRoot() { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual object Peek() { }

	public virtual object Pop() { }

	public virtual void Push(object obj) { }

}

