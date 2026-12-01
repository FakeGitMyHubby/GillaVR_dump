namespace Unity.Collections;

public sealed class NativeFixedLengthAttribute : Attribute
{
	public int FixedLength; //Field offset: 0x10

	private int GetFixedLength() { }

}

