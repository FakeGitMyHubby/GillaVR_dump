namespace System.Runtime.InteropServices;

public sealed class GuidAttribute : Attribute
{
	internal string _val; //Field offset: 0x10

	public GuidAttribute(string guid) { }

}

