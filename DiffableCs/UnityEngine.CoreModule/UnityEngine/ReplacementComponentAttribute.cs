namespace UnityEngine;

public class ReplacementComponentAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <TypeName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <DisplayName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <AlternativeMessage>k__BackingField; //Field offset: 0x20

	internal string AlternativeMessage
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReplacementComponentAttribute(string typeName, string displayName = null) { }

	[CompilerGenerated]
	public string get_DisplayName() { }

	[CompilerGenerated]
	internal void set_AlternativeMessage(string value) { }

}

