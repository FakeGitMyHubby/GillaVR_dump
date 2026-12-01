namespace UnityEngine.Bindings;

internal sealed class NativeTypeAttribute : Attribute
{
	private string <IntermediateScriptingStructName>k__BackingField; //Field offset: 0x10
	private CodegenOptions <CodegenOptions>k__BackingField; //Field offset: 0x18

	public CodegenOptions CodegenOptions
	{
		 set { } //Length: 8
	}

	public string IntermediateScriptingStructName
	{
		 set { } //Length: 8
	}

	public NativeTypeAttribute() { }

	public NativeTypeAttribute(CodegenOptions codegenOptions) { }

	public NativeTypeAttribute(CodegenOptions codegenOptions, string intermediateStructName) { }

	public void set_CodegenOptions(CodegenOptions value) { }

	public void set_IntermediateScriptingStructName(string value) { }

}

