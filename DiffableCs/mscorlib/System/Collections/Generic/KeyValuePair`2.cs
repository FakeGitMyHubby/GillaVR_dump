namespace System.Collections.Generic;

public struct KeyValuePair`2
{
	private readonly TValue key; //Field offset: 0x0
	private readonly T value; //Field offset: 0x0

	public TValue Key
	{
		 get { } //Length: 12
	}

	public T Value
	{
		 get { } //Length: 8
	}

	public KeyValuePair`2(TValue key, T value) { }

	public void Deconstruct(out TValue key, out T value) { }

	public TValue get_Key() { }

	public T get_Value() { }

	public override string ToString() { }

}

