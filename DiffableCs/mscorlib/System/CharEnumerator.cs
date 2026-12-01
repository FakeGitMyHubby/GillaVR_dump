namespace System;

public sealed class CharEnumerator : T, Func<Scale, Scale, bool>, T, Func<InputControl, double, InputEventPtr, bool>
{
	private string _str; //Field offset: 0x10
	private int _index; //Field offset: 0x18
	private char _currentElement; //Field offset: 0x1C

	public char Current
	{
		 get { } //Length: 156
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 44
	}

	internal CharEnumerator(string str) { }

	internal CharEnumerator() { }

	public object Clone() { }

	public void Dispose() { }

	public char get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

	private object System.Collections.IEnumerator.get_Current() { }

}

