namespace UnityEngine.Rendering;

public static class FSRUtils
{
	public static class Priorities
	{
		public const int assetsCreateShaderMenuPriority = null; //Field offset: 0x0
		public const int assetsCreateRenderingMenuPriority = null; //Field offset: 0x0
		public const int editMenuPriority = null; //Field offset: 0x0
		public const int gameObjectMenuPriority = null; //Field offset: 0x0
		public const int srpLensFlareMenuPriority = null; //Field offset: 0x0
		public const int scriptingPriority = null; //Field offset: 0x0

	}

	internal const float kMaxSharpnessStops = null; //Field offset: 0x0
	public const float kDefaultSharpnessStops = null; //Field offset: 0x0
	public const float kDefaultSharpnessLinear = null; //Field offset: 0x0

	public static bool IsSupported() { }

	public static void SetEasuConstants(CommandBuffer cmd, Vector2 inputViewportSizeInPixels, Vector2 inputImageSizeInPixels, Vector2 outputImageSizeInPixels) { }

	public static void SetEasuConstants(BaseCommandBuffer cmd, Vector2 inputViewportSizeInPixels, Vector2 inputImageSizeInPixels, Vector2 outputImageSizeInPixels) { }

	public static void SetRcasConstants(CommandBuffer cmd, float sharpnessStops = null) { }

	public static void SetRcasConstants(BaseCommandBuffer cmd, float sharpnessStops = null) { }

	public static void SetRcasConstantsLinear(CommandBuffer cmd, float sharpnessLinear = null) { }

	public static void SetRcasConstantsLinear(RasterCommandBuffer cmd, float sharpnessLinear = null) { }

}

