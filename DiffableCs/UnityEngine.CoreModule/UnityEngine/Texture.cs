namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Texture.h")]
[NativeHeader("Runtime/Streaming/TextureStreamingManager.h")]
[UsedByNativeCode]
public class Texture : Object
{
	public static readonly int GenerateAllMips; //Field offset: 0x0

	internal ColorSpace activeTextureColorSpace
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements"})]
		 get { } //Length: 24
	}

	public int anisoLevel
	{
		 get { } //Length: 156
		 set { } //Length: 172
	}

	public virtual TextureDimension dimension
	{
		 get { } //Length: 4
		 set { } //Length: 56
	}

	public FilterMode filterMode
	{
		 get { } //Length: 156
		 set { } //Length: 172
	}

	public virtual GraphicsFormat graphicsFormat
	{
		 get { } //Length: 88
	}

	public virtual int height
	{
		 get { } //Length: 4
		 set { } //Length: 56
	}

	public virtual bool isReadable
	{
		 get { } //Length: 156
	}

	public float mipMapBias
	{
		 get { } //Length: 156
		 set { } //Length: 172
	}

	public int mipmapCount
	{
		[NativeName("GetMipmapCount")]
		 get { } //Length: 156
	}

	public static bool streamingTextureDiscardUnusedMips
	{
		[FreeFunction(Name = "GetTextureStreamingManager().GetDiscardUnusedMips")]
		 get { } //Length: 40
		[FreeFunction(Name = "GetTextureStreamingManager().SetDiscardUnusedMips")]
		 set { } //Length: 60
	}

	public Vector2 texelSize
	{
		[NativeName("GetTexelSize")]
		 get { } //Length: 180
	}

	public uint updateCount
	{
		 get { } //Length: 156
	}

	public virtual int width
	{
		 get { } //Length: 4
		 set { } //Length: 56
	}

	public TextureWrapMode wrapMode
	{
		[NativeName("GetWrapModeU")]
		 get { } //Length: 156
		 set { } //Length: 172
	}

	public TextureWrapMode wrapModeU
	{
		 set { } //Length: 172
	}

	public TextureWrapMode wrapModeV
	{
		 set { } //Length: 172
	}

	public TextureWrapMode wrapModeW
	{
		 set { } //Length: 172
	}

	private static Texture() { }

	protected Texture() { }

	internal UnityException CreateNativeArrayLengthOverflowException() { }

	internal UnityException CreateNonReadableException(Texture t) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements"})]
	internal ColorSpace get_activeTextureColorSpace() { }

	public int get_anisoLevel() { }

	private static int get_anisoLevel_Injected(nint _unity_self) { }

	public virtual TextureDimension get_dimension() { }

	public FilterMode get_filterMode() { }

	private static FilterMode get_filterMode_Injected(nint _unity_self) { }

	public virtual GraphicsFormat get_graphicsFormat() { }

	public virtual int get_height() { }

	public virtual bool get_isReadable() { }

	private static bool get_isReadable_Injected(nint _unity_self) { }

	public float get_mipMapBias() { }

	private static float get_mipMapBias_Injected(nint _unity_self) { }

	[NativeName("GetMipmapCount")]
	public int get_mipmapCount() { }

	private static int get_mipmapCount_Injected(nint _unity_self) { }

	[FreeFunction(Name = "GetTextureStreamingManager().GetDiscardUnusedMips")]
	public static bool get_streamingTextureDiscardUnusedMips() { }

	[NativeName("GetTexelSize")]
	public Vector2 get_texelSize() { }

	private static void get_texelSize_Injected(nint _unity_self, out Vector2 ret) { }

	public uint get_updateCount() { }

	private static uint get_updateCount_Injected(nint _unity_self) { }

	public virtual int get_width() { }

	[NativeName("GetWrapModeU")]
	public TextureWrapMode get_wrapMode() { }

	private static TextureWrapMode get_wrapMode_Injected(nint _unity_self) { }

	[NativeMethod(IsThreadSafe = True)]
	private int GetDataHeight() { }

	private static int GetDataHeight_Injected(nint _unity_self) { }

	[NativeMethod(IsThreadSafe = True)]
	private int GetDataWidth() { }

	private static int GetDataWidth_Injected(nint _unity_self) { }

	[NativeMethod(IsThreadSafe = True)]
	private TextureDimension GetDimension() { }

	private static TextureDimension GetDimension_Injected(nint _unity_self) { }

	public nint GetNativeTexturePtr() { }

	private static nint GetNativeTexturePtr_Injected(nint _unity_self) { }

	internal ulong GetPixelDataOffset(int mipLevel, int element = null) { }

	private static ulong GetPixelDataOffset_Injected(nint _unity_self, int mipLevel, int element) { }

	internal ulong GetPixelDataSize(int mipLevel, int element = null) { }

	private static ulong GetPixelDataSize_Injected(nint _unity_self, int mipLevel, int element) { }

	internal TextureColorSpace GetTextureColorSpace(bool linear) { }

	internal TextureColorSpace GetTextureColorSpace(GraphicsFormat format) { }

	[NativeMethod("GetWritableImageData")]
	private protected nint GetWritableImageDataImpl(int element, int mipLevel, int depthSlice) { }

	private static nint GetWritableImageDataImpl_Injected(nint _unity_self, int element, int mipLevel, int depthSlice) { }

	public void IncrementUpdateCount() { }

	private static void IncrementUpdateCount_Injected(nint _unity_self) { }

	[NativeMethod("GetActiveTextureColorSpace")]
	private int Internal_GetActiveTextureColorSpace() { }

	private static int Internal_GetActiveTextureColorSpace_Injected(nint _unity_self) { }

	public void set_anisoLevel(int value) { }

	private static void set_anisoLevel_Injected(nint _unity_self, int value) { }

	public virtual void set_dimension(TextureDimension value) { }

	public void set_filterMode(FilterMode value) { }

	private static void set_filterMode_Injected(nint _unity_self, FilterMode value) { }

	public virtual void set_height(int value) { }

	public void set_mipMapBias(float value) { }

	private static void set_mipMapBias_Injected(nint _unity_self, float value) { }

	[FreeFunction(Name = "GetTextureStreamingManager().SetDiscardUnusedMips")]
	public static void set_streamingTextureDiscardUnusedMips(bool value) { }

	public virtual void set_width(int value) { }

	public void set_wrapMode(TextureWrapMode value) { }

	private static void set_wrapMode_Injected(nint _unity_self, TextureWrapMode value) { }

	public void set_wrapModeU(TextureWrapMode value) { }

	private static void set_wrapModeU_Injected(nint _unity_self, TextureWrapMode value) { }

	public void set_wrapModeV(TextureWrapMode value) { }

	private static void set_wrapModeV_Injected(nint _unity_self, TextureWrapMode value) { }

	public void set_wrapModeW(TextureWrapMode value) { }

	private static void set_wrapModeW_Injected(nint _unity_self, TextureWrapMode value) { }

	public static void SetStreamingTextureMaterialDebugProperties(int materialTextureSlot) { }

	[FreeFunction("GetTextureStreamingManager().SetStreamingTextureMaterialDebugPropertiesWithSlot")]
	private static void SetStreamingTextureMaterialDebugPropertiesWithSlot(int materialTextureSlot) { }

	internal bool ValidateFormat(GraphicsFormat format, GraphicsFormatUsage usage) { }

	internal bool ValidateFormat(TextureFormat format) { }

}

