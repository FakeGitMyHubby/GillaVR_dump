namespace UnityEngine;

[AttributeUsage(1, AllowMultiple = True)]
[RequiredByNativeCode]
public sealed class MakeSerializableAttribute : Attribute
{
	private Type serializableType; //Field offset: 0x10

	[RequiredByNativeCode]
	private Type GetSerializableType() { }

}

