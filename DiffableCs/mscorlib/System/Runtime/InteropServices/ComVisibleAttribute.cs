namespace System.Runtime.InteropServices;

public sealed class ComVisibleAttribute : Attribute
{
	internal bool _val; //Field offset: 0x10

	public ComVisibleAttribute(bool visibility) { }

}

