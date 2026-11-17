namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Camera/Camera.h")]
[NativeHeader("Runtime/Graphics/RenderTexture.h")]
[NativeHeader("Runtime/Graphics/RenderBufferManager.h")]
[UsedByNativeCode]
public class RenderTexture : Texture
{

	public static RenderTexture active
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int antiAliasing
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool autoGenerateMips
	{
		 set { } //Length: 128
	}

	public bool bindTextureMS
	{
		 get { } //Length: 120
	}

	public RenderBuffer colorBuffer
	{
		 get { } //Length: 4
	}

	public RenderBuffer depthBuffer
	{
		 get { } //Length: 4
	}

	public GraphicsFormat depthStencilFormat
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public RenderTextureDescriptor descriptor
	{
		 get { } //Length: 60
	}

	public override TextureDimension dimension
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool enableRandomWrite
	{
		 set { } //Length: 128
	}

	public bool enableShadingRate
	{
		 get { } //Length: 120
	}

	public RenderTextureFormat format
	{
		 get { } //Length: 176
	}

	public GraphicsFormat graphicsFormat
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public override int height
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	[NativeProperty("SRGBReadWrite")]
	public bool sRGB
	{
		 get { } //Length: 120
	}

	public bool useDynamicScale
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool useDynamicScaleExplicit
	{
		 get { } //Length: 120
	}

	[NativeProperty("MipMap")]
	public bool useMipMap
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int volumeDepth
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public override int width
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, int depth, RenderTextureFormat format) { }

	public RenderTexture(RenderTexture textureToCopy) { }

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, int depth, DefaultFormat format) { }

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, int depth, GraphicsFormat format) { }

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, int depth, GraphicsFormat format, int mipCount) { }

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int mipCount) { }

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat) { }

	public RenderTexture(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, int depth) { }

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, int depth, RenderTextureFormat format, int mipCount) { }

	public RenderTexture(RenderTextureDescriptor desc) { }

	[RequiredByNativeCode]
	protected internal RenderTexture() { }

	public void ApplyDynamicScale() { }

	private static void ApplyDynamicScale_Injected(nint _unity_self) { }

	public bool Create() { }

	private static bool Create_Injected(nint _unity_self) { }

	public static RenderTexture get_active() { }

	public int get_antiAliasing() { }

	private static int get_antiAliasing_Injected(nint _unity_self) { }

	public bool get_bindTextureMS() { }

	private static bool get_bindTextureMS_Injected(nint _unity_self) { }

	public RenderBuffer get_colorBuffer() { }

	public RenderBuffer get_depthBuffer() { }

	public GraphicsFormat get_depthStencilFormat() { }

	private static GraphicsFormat get_depthStencilFormat_Injected(nint _unity_self) { }

	public RenderTextureDescriptor get_descriptor() { }

	public override TextureDimension get_dimension() { }

	private static TextureDimension get_dimension_Injected(nint _unity_self) { }

	public bool get_enableShadingRate() { }

	private static bool get_enableShadingRate_Injected(nint _unity_self) { }

	public RenderTextureFormat get_format() { }

	public GraphicsFormat get_graphicsFormat() { }

	public override int get_height() { }

	private static int get_height_Injected(nint _unity_self) { }

	public bool get_sRGB() { }

	private static bool get_sRGB_Injected(nint _unity_self) { }

	public bool get_useDynamicScale() { }

	private static bool get_useDynamicScale_Injected(nint _unity_self) { }

	public bool get_useDynamicScaleExplicit() { }

	private static bool get_useDynamicScaleExplicit_Injected(nint _unity_self) { }

	public bool get_useMipMap() { }

	private static bool get_useMipMap_Injected(nint _unity_self) { }

	public int get_volumeDepth() { }

	private static int get_volumeDepth_Injected(nint _unity_self) { }

	public override int get_width() { }

	private static int get_width_Injected(nint _unity_self) { }

	[FreeFunction("RenderTexture::GetActiveAsRenderTexture")]
	private static RenderTexture GetActive() { }

	private static nint GetActive_Injected() { }

	[FreeFunction(Name = "RenderTextureScripting::GetColorBuffer", HasExplicitThis = True)]
	private RenderBuffer GetColorBuffer() { }

	private static void GetColorBuffer_Injected(nint _unity_self, out RenderBuffer ret) { }

	[NativeName("GetColorFormat")]
	private GraphicsFormat GetColorFormat(bool suppressWarnings) { }

	private static GraphicsFormat GetColorFormat_Injected(nint _unity_self, bool suppressWarnings) { }

	internal static GraphicsFormat GetCompatibleFormat(RenderTextureFormat renderTextureFormat, RenderTextureReadWrite readWrite) { }

	internal static GraphicsFormat GetDefaultColorFormat(DefaultFormat format) { }

	internal static GraphicsFormat GetDefaultDepthStencilFormat(DefaultFormat format, int depth) { }

	[FreeFunction(Name = "RenderTextureScripting::GetDepthBuffer", HasExplicitThis = True)]
	private RenderBuffer GetDepthBuffer() { }

	private static void GetDepthBuffer_Injected(nint _unity_self, out RenderBuffer ret) { }

	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, bool requestedShadowMap) { }

	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, ShadowSamplingMode shadowSamplingMode) { }

	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, DefaultFormat format) { }

	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, RenderTextureFormat format, bool disableFallback = null) { }

	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, GraphicsFormat colorFormat) { }

	[NativeName("GetRenderTextureDesc")]
	private RenderTextureDescriptor GetDescriptor() { }

	private static void GetDescriptor_Injected(nint _unity_self, out RenderTextureDescriptor ret) { }

	public nint GetNativeDepthBufferPtr() { }

	private static nint GetNativeDepthBufferPtr_Injected(nint _unity_self) { }

	internal static ShadowSamplingMode GetShadowSamplingModeForFormat(RenderTextureFormat format) { }

	internal static ShadowSamplingMode GetShadowSamplingModeForFormat(DefaultFormat format) { }

	public static RenderTexture GetTemporary(RenderTextureDescriptor desc) { }

	[FreeFunction("GetRenderBufferManager().GetTextures().GetTempBuffer")]
	private static RenderTexture GetTemporary_Internal(RenderTextureDescriptor desc) { }

	private static nint GetTemporary_Internal_Injected(in RenderTextureDescriptor desc) { }

	private void Initialize(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite, int mipCount) { }

	[FreeFunction("RenderTextureScripting::Create")]
	private static void Internal_Create(RenderTexture rt) { }

	public bool IsCreated() { }

	private static bool IsCreated_Injected(nint _unity_self) { }

	public void Release() { }

	private static void Release_Injected(nint _unity_self) { }

	[FreeFunction("GetRenderBufferManager().GetTextures().ReleaseTempBuffer")]
	public static void ReleaseTemporary(RenderTexture temp) { }

	private static void ReleaseTemporary_Injected(nint temp) { }

	public static void set_active(RenderTexture value) { }

	public void set_antiAliasing(int value) { }

	private static void set_antiAliasing_Injected(nint _unity_self, int value) { }

	public void set_autoGenerateMips(bool value) { }

	private static void set_autoGenerateMips_Injected(nint _unity_self, bool value) { }

	public void set_depthStencilFormat(GraphicsFormat value) { }

	private static void set_depthStencilFormat_Injected(nint _unity_self, GraphicsFormat value) { }

	public override void set_dimension(TextureDimension value) { }

	private static void set_dimension_Injected(nint _unity_self, TextureDimension value) { }

	public void set_enableRandomWrite(bool value) { }

	private static void set_enableRandomWrite_Injected(nint _unity_self, bool value) { }

	public void set_graphicsFormat(GraphicsFormat value) { }

	public override void set_height(int value) { }

	private static void set_height_Injected(nint _unity_self, int value) { }

	public void set_useDynamicScale(bool value) { }

	private static void set_useDynamicScale_Injected(nint _unity_self, bool value) { }

	public void set_useMipMap(bool value) { }

	private static void set_useMipMap_Injected(nint _unity_self, bool value) { }

	public void set_volumeDepth(int value) { }

	private static void set_volumeDepth_Injected(nint _unity_self, int value) { }

	public override void set_width(int value) { }

	private static void set_width_Injected(nint _unity_self, int value) { }

	[FreeFunction("RenderTextureScripting::SetActive")]
	private static void SetActive(RenderTexture rt) { }

	private static void SetActive_Injected(nint rt) { }

	[NativeName("SetColorFormat")]
	private void SetColorFormat(GraphicsFormat format) { }

	private static void SetColorFormat_Injected(nint _unity_self, GraphicsFormat format) { }

	private void SetMipMapCount(int count) { }

	private static void SetMipMapCount_Injected(nint _unity_self, int count) { }

	[NativeName("SetRenderTextureDescFromScript")]
	private void SetRenderTextureDescriptor(RenderTextureDescriptor desc) { }

	private static void SetRenderTextureDescriptor_Injected(nint _unity_self, in RenderTextureDescriptor desc) { }

	internal void SetShadowSamplingMode(ShadowSamplingMode samplingMode) { }

	private static void SetShadowSamplingMode_Injected(nint _unity_self, ShadowSamplingMode samplingMode) { }

	internal void SetSRGBReadWrite(bool srgb) { }

	private static void SetSRGBReadWrite_Injected(nint _unity_self, bool srgb) { }

	private static void ValidateRenderTextureDesc(ref RenderTextureDescriptor desc) { }

	internal static void WarnAboutFallbackTo16BitsDepth(RenderTextureFormat format) { }

}

