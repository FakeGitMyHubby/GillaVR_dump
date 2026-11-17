namespace UnityEngine.UIElements.UIR;

internal static class Shaders
{
	public static readonly string k_AtlasBlit; //Field offset: 0x0
	public static readonly string k_Default; //Field offset: 0x8
	public static readonly string k_RuntimeGaussianBlur; //Field offset: 0x10
	public static readonly string k_RuntimeColorEffect; //Field offset: 0x18
	public static readonly string k_ColorConversionBlit; //Field offset: 0x20
	public static readonly string k_ForceGammaKeyword; //Field offset: 0x28
	public static readonly string k_TextureSlotCount1; //Field offset: 0x30
	public static readonly string k_TextureSlotCount2; //Field offset: 0x38
	public static readonly string k_TextureSlotCount4; //Field offset: 0x40
	public static readonly string k_ForceRenderTypeSolid; //Field offset: 0x48
	public static readonly string k_ForceRenderTypeTextured; //Field offset: 0x50
	public static readonly string k_ForceRenderTypeText; //Field offset: 0x58
	public static readonly string k_ForceRenderTypeSvgGradient; //Field offset: 0x60
	private static Material s_DefaultMaterial; //Field offset: 0x68
	private static int s_RefCount; //Field offset: 0x70

	public static Material defaultMaterial
	{
		 get { } //Length: 92
	}

	private static Shaders() { }

	public static void Acquire() { }

	public static Material get_defaultMaterial() { }

	private static Material GetOrCreateMaterial(ref Material material, string shaderName) { }

	public static void Release() { }

}

