namespace UnityEngine.Rendering;

public static class MaterialQualityUtilities
{
	public static string[] KeywordNames; //Field offset: 0x0
	public static string[] EnumNames; //Field offset: 0x8
	public static ShaderKeyword[] Keywords; //Field offset: 0x10

	private static MaterialQualityUtilities() { }

	public static MaterialQuality FromIndex(int index) { }

	public static MaterialQuality GetClosestQuality(MaterialQuality availableLevels, MaterialQuality requestedLevel) { }

	public static MaterialQuality GetHighestQuality(MaterialQuality levels) { }

	public static void SetGlobalShaderKeywords(MaterialQuality level) { }

	public static void SetGlobalShaderKeywords(MaterialQuality level, CommandBuffer cmd) { }

	public static int ToFirstIndex(MaterialQuality level) { }

}

