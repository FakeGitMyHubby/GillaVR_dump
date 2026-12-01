namespace System.Diagnostics;

public sealed class DebuggerTypeProxyAttribute : Attribute
{
	private string typeName; //Field offset: 0x10

	public DebuggerTypeProxyAttribute(Type type) { }

}

