namespace UnityEngine.Bindings;

[AttributeUsage(28)]
[VisibleToOtherModules]
internal sealed class NativeTypeAttribute : Attribute
{
	[CompilerGenerated]
	private string <IntermediateScriptingStructName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private CodegenOptions <CodegenOptions>k__BackingField; //Field offset: 0x18

	public CodegenOptions CodegenOptions
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string IntermediateScriptingStructName
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NativeTypeAttribute() { }

	public NativeTypeAttribute(CodegenOptions codegenOptions) { }

	public NativeTypeAttribute(CodegenOptions codegenOptions, string intermediateStructName) { }

	[CompilerGenerated]
	public void set_CodegenOptions(CodegenOptions value) { }

	[CompilerGenerated]
	public void set_IntermediateScriptingStructName(string value) { }

}

