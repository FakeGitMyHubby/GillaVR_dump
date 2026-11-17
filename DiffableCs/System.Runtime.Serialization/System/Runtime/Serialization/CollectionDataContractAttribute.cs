namespace System.Runtime.Serialization;

[AttributeUsage(12, Inherited = False, AllowMultiple = False)]
public sealed class CollectionDataContractAttribute : Attribute
{
	private string name; //Field offset: 0x10
	private string ns; //Field offset: 0x18
	private string itemName; //Field offset: 0x20
	private string keyName; //Field offset: 0x28
	private string valueName; //Field offset: 0x30
	private bool isReference; //Field offset: 0x38
	private bool isNameSetExplicitly; //Field offset: 0x39
	private bool isNamespaceSetExplicitly; //Field offset: 0x3A
	private bool isItemNameSetExplicitly; //Field offset: 0x3B
	private bool isKeyNameSetExplicitly; //Field offset: 0x3C
	private bool isValueNameSetExplicitly; //Field offset: 0x3D

	public bool IsItemNameSetExplicitly
	{
		 get { } //Length: 8
	}

	public bool IsKeyNameSetExplicitly
	{
		 get { } //Length: 8
	}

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

	public bool IsValueNameSetExplicitly
	{
		 get { } //Length: 8
	}

	public string ItemName
	{
		 get { } //Length: 8
	}

	public string KeyName
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public string Namespace
	{
		 get { } //Length: 8
	}

	public string ValueName
	{
		 get { } //Length: 8
	}

	public bool get_IsItemNameSetExplicitly() { }

	public bool get_IsKeyNameSetExplicitly() { }

	public bool get_IsNameSetExplicitly() { }

	public bool get_IsNamespaceSetExplicitly() { }

	public bool get_IsReference() { }

	public bool get_IsValueNameSetExplicitly() { }

	public string get_ItemName() { }

	public string get_KeyName() { }

	public string get_Name() { }

	public string get_Namespace() { }

	public string get_ValueName() { }

}

