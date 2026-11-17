namespace System.ComponentModel;

internal class ArraySubsetEnumerator : T
{
	private Array array; //Field offset: 0x10
	private int total; //Field offset: 0x18
	private int current; //Field offset: 0x1C

	public object Current
	{
		 get { } //Length: 92
	}

	public ArraySubsetEnumerator(Array array, int count) { }

	public object get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

}

