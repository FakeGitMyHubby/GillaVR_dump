namespace Fusion.Analyzer;

[AttributeUsage(12, AllowMultiple = True)]
public class GenerateIntrusiveLinkedListAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly string <NodeField>k__BackingField; //Field offset: 0x10
	public string GlobalAlias; //Field offset: 0x18
	public bool GenerateAsClass; //Field offset: 0x20
	public string FreeMethod; //Field offset: 0x28

	public string NodeField
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GenerateIntrusiveLinkedListAttribute(string nodeField = null) { }

	[CompilerGenerated]
	public string get_NodeField() { }

}

