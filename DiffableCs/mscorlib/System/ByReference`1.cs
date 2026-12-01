namespace System;

internal struct ByReference`1
{
	private nint _value; //Field offset: 0x0

	public T Value
	{
		 get { } //Length: 52
	}

	public ByReference`1(ref T value) { }

	public T get_Value() { }

}

