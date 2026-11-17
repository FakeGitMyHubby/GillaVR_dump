namespace System.Runtime.Serialization;

[AttributeUsage(12, Inherited = True, AllowMultiple = True)]
public sealed class KnownTypeAttribute : Attribute
{
	private string methodName; //Field offset: 0x10
	private Type type; //Field offset: 0x18

	public string MethodName
	{
		 get { } //Length: 8
	}

	public Type Type
	{
		 get { } //Length: 8
	}

	public string get_MethodName() { }

	public Type get_Type() { }

}

