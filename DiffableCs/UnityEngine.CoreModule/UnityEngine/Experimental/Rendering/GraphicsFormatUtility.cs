namespace UnityEngine.Experimental.Rendering;

public class GraphicsFormatUtility
{
	private static readonly GraphicsFormat[] tableNoStencil; //Field offset: 0x0
	private static readonly GraphicsFormat[] tableStencil; //Field offset: 0x8

	private static GraphicsFormatUtility() { }

	internal static bool CanDecompressFormat(GraphicsFormat format) { }

	private static bool CanDecompressFormat(GraphicsFormat format, bool wholeImage) { }

	public static uint GetAlphaComponentCount(GraphicsFormat format) { }

	public static uint GetBlockSize(GraphicsFormat format) { }

	public static uint GetComponentCount(GraphicsFormat format) { }

	public static int GetDepthBits(GraphicsFormat format) { }

	public static GraphicsFormat GetDepthStencilFormat(int depthBits) { }

	public static GraphicsFormat GetDepthStencilFormat(int minimumDepthBits, int minimumStencilBits) { }

	private static GraphicsFormat GetDepthStencilFormatFromBitsLegacy_Native(int minimumDepthBits) { }

	internal static GraphicsFormat GetFormat(Texture texture) { }

	private static GraphicsFormat GetFormat_Injected(nint texture) { }

	public static string GetFormatString(GraphicsFormat format) { }

	private static void GetFormatString_Injected(GraphicsFormat format, out ManagedSpanWrapper ret) { }

	public static GraphicsFormat GetGraphicsFormat(TextureFormat format, bool isSRGB) { }

	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, bool isSRGB) { }

	private static GraphicsFormat GetGraphicsFormat_Native_RenderTextureFormat(RenderTextureFormat format, bool isSRGB) { }

	private static GraphicsFormat GetGraphicsFormat_Native_TextureFormat(TextureFormat format, bool isSRGB) { }

	public static GraphicsFormat GetLinearFormat(GraphicsFormat format) { }

	public static RenderTextureFormat GetRenderTextureFormat(GraphicsFormat format) { }

	public static GraphicsFormat GetSRGBFormat(GraphicsFormat format) { }

	public static FormatSwizzle GetSwizzleA(GraphicsFormat format) { }

	public static FormatSwizzle GetSwizzleB(GraphicsFormat format) { }

	public static FormatSwizzle GetSwizzleG(GraphicsFormat format) { }

	public static FormatSwizzle GetSwizzleR(GraphicsFormat format) { }

	public static bool HasAlphaChannel(GraphicsFormat format) { }

	public static bool IsAlphaOnlyFormat(GraphicsFormat format) { }

	public static bool IsCompressedFormat(TextureFormat format) { }

	private static bool IsCompressedFormat_Native_TextureFormat(TextureFormat format) { }

	public static bool IsCrunchFormat(TextureFormat format) { }

	public static bool IsDepthFormat(GraphicsFormat format) { }

	public static bool IsDepthStencilFormat(GraphicsFormat format) { }

	public static bool IsPVRTCFormat(GraphicsFormat format) { }

	public static bool IsSRGBFormat(GraphicsFormat format) { }

	public static bool IsStencilFormat(GraphicsFormat format) { }

}

