namespace System.Runtime.Serialization;

[AttributeUsage(3, Inherited = False, AllowMultiple = True)]
public sealed class ContractNamespaceAttribute : Attribute
{
	private string clrNamespace; //Field offset: 0x10
	private string contractNamespace; //Field offset: 0x18

	public string ClrNamespace
	{
		 get { } //Length: 8
	}

	public string ContractNamespace
	{
		 get { } //Length: 8
	}

	public string get_ClrNamespace() { }

	public string get_ContractNamespace() { }

}

