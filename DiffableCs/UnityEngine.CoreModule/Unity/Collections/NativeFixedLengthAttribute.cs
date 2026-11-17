namespace Unity.Collections;

[AttributeUsage(256)]
[RequiredByNativeCode]
public sealed class NativeFixedLengthAttribute : Attribute
{
	public int FixedLength; //Field offset: 0x10

	[RequiredByNativeCode]
	private int GetFixedLength() { }

}

