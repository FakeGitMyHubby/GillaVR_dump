namespace UnityEngine.Rendering;

[AttributeUsage(256)]
public class SurfaceDataAttributes : Attribute
{
	public string[] displayNames; //Field offset: 0x10
	public bool isDirection; //Field offset: 0x18
	public bool sRGBDisplay; //Field offset: 0x19
	public FieldPrecision precision; //Field offset: 0x1C
	public bool checkIsNormalized; //Field offset: 0x20
	public string preprocessor; //Field offset: 0x28

	public SurfaceDataAttributes(string displayName = null, bool isDirection = null, bool sRGBDisplay = null, FieldPrecision precision = null, bool checkIsNormalized = null, string preprocessor = null) { }

	public SurfaceDataAttributes(string[] displayNames, bool isDirection = null, bool sRGBDisplay = null, FieldPrecision precision = null, bool checkIsNormalized = null, string preprocessor = null) { }

}

