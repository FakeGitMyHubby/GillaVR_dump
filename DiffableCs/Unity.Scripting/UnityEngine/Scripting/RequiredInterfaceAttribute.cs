namespace UnityEngine.Scripting;

[AttributeUsage(1036, AllowMultiple = True)]
public class RequiredInterfaceAttribute : Attribute
{

	[NullableContext(1)]
	public RequiredInterfaceAttribute(Type interfaceType) { }

}

