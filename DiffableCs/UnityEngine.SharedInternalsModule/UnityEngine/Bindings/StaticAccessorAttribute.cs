namespace UnityEngine.Bindings;

internal class StaticAccessorAttribute : Attribute
{
	private string <Name>k__BackingField; //Field offset: 0x10
	private StaticAccessorType <Type>k__BackingField; //Field offset: 0x18

	public string Name
	{
		 set { } //Length: 8
	}

	public StaticAccessorType Type
	{
		 set { } //Length: 8
	}

	internal StaticAccessorAttribute(string name) { }

	public StaticAccessorAttribute(string name, StaticAccessorType type) { }

	public void set_Name(string value) { }

	public void set_Type(StaticAccessorType value) { }

}

