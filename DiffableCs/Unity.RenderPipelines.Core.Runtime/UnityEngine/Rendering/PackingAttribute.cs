namespace UnityEngine.Rendering;

[AttributeUsage(256, AllowMultiple = True)]
public class PackingAttribute : Attribute
{
	public string[] displayNames; //Field offset: 0x10
	public float[] range; //Field offset: 0x18
	public FieldPacking packingScheme; //Field offset: 0x20
	public int offsetInSource; //Field offset: 0x24
	public int sizeInBits; //Field offset: 0x28
	public bool isDirection; //Field offset: 0x2C
	public bool sRGBDisplay; //Field offset: 0x2D
	public bool checkIsNormalized; //Field offset: 0x2E
	public string preprocessor; //Field offset: 0x30

	public PackingAttribute(string[] displayNames, FieldPacking packingScheme = null, int bitSize = null, int offsetInSource = null, float minValue = null, float maxValue = null, bool isDirection = null, bool sRGBDisplay = null, bool checkIsNormalized = null, string preprocessor = null) { }

	public PackingAttribute(string displayName = null, FieldPacking packingScheme = null, int bitSize = null, int offsetInSource = null, float minValue = null, float maxValue = null, bool isDirection = null, bool sRGBDisplay = null, bool checkIsNormalized = null, string preprocessor = null) { }

}

