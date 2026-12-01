namespace Fusion.Analyzer;

public class GenerateIntrusiveLinkedListAttribute : Attribute
{
	private readonly string <NodeField>k__BackingField; //Field offset: 0x10
	public string GlobalAlias; //Field offset: 0x18
	public bool GenerateAsClass; //Field offset: 0x20
	public string FreeMethod; //Field offset: 0x28

	public string NodeField
	{
		 get { } //Length: 8
	}

	public GenerateIntrusiveLinkedListAttribute(string nodeField = null) { }

	public string get_NodeField() { }

}

