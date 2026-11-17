namespace System.Runtime.Serialization;

[AttributeUsage(28, Inherited = False, AllowMultiple = False)]
public sealed class DataContractAttribute : Attribute
{
	private string name; //Field offset: 0x10
	private string ns; //Field offset: 0x18
	private bool isNameSetExplicitly; //Field offset: 0x20
	private bool isNamespaceSetExplicitly; //Field offset: 0x21
	private bool isReference; //Field offset: 0x22
	private bool isReferenceSetExplicitly; //Field offset: 0x23

	public bool IsNameSetExplicitly
	{
		 get { } //Length: 8
	}

	public bool IsNamespaceSetExplicitly
	{
		 get { } //Length: 8
	}

	public bool IsReference
	{
		 get { } //Length: 8
	}

	public bool IsReferenceSetExplicitly
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public string Namespace
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public DataContractAttribute() { }

	public bool get_IsNameSetExplicitly() { }

	public bool get_IsNamespaceSetExplicitly() { }

	public bool get_IsReference() { }

	public bool get_IsReferenceSetExplicitly() { }

	public string get_Name() { }

	public string get_Namespace() { }

	public void set_Name(string value) { }

	public void set_Namespace(string value) { }

}

