namespace UnityEngine.UIElements;

public class UxmlElementAttribute : Attribute
{
	public readonly string name; //Field offset: 0x10
	internal readonly Type[] supportedChildTypes; //Field offset: 0x18

	public UxmlElementAttribute(string uxmlName) { }

	public UxmlElementAttribute(string uxmlName, Type[] supportedTypes) { }

}

