namespace System.Runtime.InteropServices;

public sealed class FieldOffsetAttribute : Attribute
{
	internal int _val; //Field offset: 0x10

	public FieldOffsetAttribute(int offset) { }

}

