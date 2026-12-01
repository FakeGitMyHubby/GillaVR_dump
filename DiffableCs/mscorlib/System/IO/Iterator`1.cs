namespace System.IO;

internal abstract class Iterator`1 : T, IEnumerable<object>, T, IEnumerable<Object>, T
{
	private int _threadId; //Field offset: 0x0
	internal int state; //Field offset: 0x0
	internal T current; //Field offset: 0x0

	public T Current
	{
		 get { } //Length: 8
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 8
	}

	public Iterator`1() { }

	protected abstract Iterator<T> Clone() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public T get_Current() { }

	public IEnumerator<T> GetEnumerator() { }

	public abstract bool MoveNext() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private object System.Collections.IEnumerator.get_Current() { }

	private void System.Collections.IEnumerator.Reset() { }

}

