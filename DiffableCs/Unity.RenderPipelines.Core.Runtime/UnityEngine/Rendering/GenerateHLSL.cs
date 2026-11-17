namespace UnityEngine.Rendering;

[AttributeUsage(28)]
public class GenerateHLSL : Attribute
{
	public PackingRules packingRules; //Field offset: 0x10
	public bool containsPackedFields; //Field offset: 0x14
	public bool needAccessors; //Field offset: 0x15
	public bool needSetters; //Field offset: 0x16
	public bool needParamDebug; //Field offset: 0x17
	public int paramDefinesStart; //Field offset: 0x18
	public bool omitStructDeclaration; //Field offset: 0x1C
	public bool generateCBuffer; //Field offset: 0x1D
	public int constantRegister; //Field offset: 0x20
	public string sourcePath; //Field offset: 0x28

	public GenerateHLSL(PackingRules rules = null, bool needAccessors = null, bool needSetters = null, bool needParamDebug = null, int paramDefinesStart = null, bool omitStructDeclaration = null, bool containsPackedFields = null, bool generateCBuffer = null, int constantRegister = null, string sourcePath = null) { }

}

