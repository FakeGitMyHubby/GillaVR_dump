namespace System.CodeDom.Compiler;

public sealed class GeneratedCodeAttribute : Attribute
{
	private readonly string tool; //Field offset: 0x10
	private readonly string version; //Field offset: 0x18

	public GeneratedCodeAttribute(string tool, string version) { }

}

