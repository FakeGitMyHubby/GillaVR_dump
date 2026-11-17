namespace System.Runtime.InteropServices;

[AttributeUsage(4, Inherited = False)]
[ComVisible(True)]
public sealed class ComDefaultInterfaceAttribute : Attribute
{
	internal Type _val; //Field offset: 0x10

	public ComDefaultInterfaceAttribute(Type defaultInterface) { }

}

