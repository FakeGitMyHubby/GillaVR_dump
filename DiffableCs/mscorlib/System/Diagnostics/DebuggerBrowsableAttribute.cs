namespace System.Diagnostics;

public sealed class DebuggerBrowsableAttribute : Attribute
{
	private DebuggerBrowsableState state; //Field offset: 0x10

	public DebuggerBrowsableAttribute(DebuggerBrowsableState state) { }

}

