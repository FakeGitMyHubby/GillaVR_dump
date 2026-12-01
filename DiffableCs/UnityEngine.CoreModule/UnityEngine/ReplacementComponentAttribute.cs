namespace UnityEngine;

public class ReplacementComponentAttribute : Attribute
{
	private readonly string <TypeName>k__BackingField; //Field offset: 0x10
	private readonly string <DisplayName>k__BackingField; //Field offset: 0x18
	private string <AlternativeMessage>k__BackingField; //Field offset: 0x20

	internal string AlternativeMessage
	{
		 set { } //Length: 8
	}

	public string DisplayName
	{
		 get { } //Length: 8
	}

	public ReplacementComponentAttribute(string typeName, string displayName = null) { }

	public string get_DisplayName() { }

	internal void set_AlternativeMessage(string value) { }

}

