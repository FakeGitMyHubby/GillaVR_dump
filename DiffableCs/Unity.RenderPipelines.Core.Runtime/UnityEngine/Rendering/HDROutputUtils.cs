namespace UnityEngine.Rendering;

public static class HDROutputUtils
{
	public struct HDRDisplayInformation
	{
		public int maxFullFrameToneMapLuminance; //Field offset: 0x0
		public int maxToneMapLuminance; //Field offset: 0x4
		public int minToneMapLuminance; //Field offset: 0x8
		public float paperWhiteNits; //Field offset: 0xC

		public HDRDisplayInformation(int maxFullFrameToneMapLuminance, int maxToneMapLuminance, int minToneMapLuminance, float hdrPaperWhiteNits) { }

	}

	[Flags]
	public enum Operation : int
	{
		None = null,
		ColorConversion = null,
		ColorEncoding = null,
	}

	public static class ShaderKeywords
	{
		public const string HDR_COLORSPACE_CONVERSION = null; //Field offset: 0x0
		public const string HDR_ENCODING = null; //Field offset: 0x0
		public const string HDR_COLORSPACE_CONVERSION_AND_ENCODING = null; //Field offset: 0x0
		public const string HDR_INPUT = null; //Field offset: 0x0
		internal static readonly ShaderKeyword HDRColorSpaceConversion; //Field offset: 0x0
		internal static readonly ShaderKeyword HDREncoding; //Field offset: 0x10
		internal static readonly ShaderKeyword HDRColorSpaceConversionAndEncoding; //Field offset: 0x20
		internal static readonly ShaderKeyword HDRInput; //Field offset: 0x30

		private static ShaderKeywords() { }

	}

	private enum Stage : int
	{
		LocalBMS = null,
		LocalDisperse = null,
		BigFlip = null,
		BigDisperse = null,
	}


	public static void ConfigureHDROutput(Material material, ColorGamut gamut, Operation operations) { }

	public static void ConfigureHDROutput(MaterialPropertyBlock properties, ColorGamut gamut) { }

	public static void ConfigureHDROutput(Material material, Operation operations) { }

	public static void ConfigureHDROutput(ComputeShader computeShader, ColorGamut gamut, Operation operations) { }

	public static bool GetColorEncodingForGamut(ColorGamut gamut, out int encoding) { }

	public static bool GetColorSpaceForGamut(ColorGamut gamut, out int colorspace) { }

	public static bool IsShaderVariantValid(ShaderKeywordSet shaderKeywordSet, bool isHDREnabled) { }

}

