namespace UnityEngine;

[ExcludeFromPreset]
[HelpURL("texture-type-default")]
[NativeHeader("Runtime/Graphics/GeneratedTextures.h")]
[NativeHeader("Runtime/Graphics/Texture2D.h")]
[UsedByNativeCode]
public sealed class Texture2D : Texture
{
	[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
	[StaticAccessor("MeshDataBindings", 2)]
	public struct MeshData
	{
		[NativeDisableUnsafePtrRestriction]
		internal nint m_Ptr; //Field offset: 0x0

	}


	[StaticAccessor("builtintex", 2)]
	public static Texture2D blackTexture
	{
		 get { } //Length: 96
	}

	public TextureFormat format
	{
		[NativeName("GetTextureFormat")]
		 get { } //Length: 120
	}

	public override bool isReadable
	{
		 get { } //Length: 120
	}

	[StaticAccessor("builtintex", 2)]
	public static Texture2D whiteTexture
	{
		 get { } //Length: 96
	}

	public Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear) { }

	[ExcludeFromDocs]
	public Texture2D(int width, int height, GraphicsFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	public Texture2D(int width, int height, DefaultFormat format, TextureCreationFlags flags) { }

	internal Texture2D(int width, int height, GraphicsFormat format, TextureCreationFlags flags, int mipCount, nint nativeTex, MipmapLimitDescriptor mipmapLimitDescriptor) { }

	public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain, bool linear) { }

	public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain) { }

	internal Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear, nint nativeTex, bool createUninitialized, MipmapLimitDescriptor mipmapLimitDescriptor) { }

	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[ExcludeFromDocs]
	public void Apply(bool updateMipmaps) { }

	[ExcludeFromDocs]
	public void Apply() { }

	[NativeName("Apply")]
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	private static void ApplyImpl_Injected(nint _unity_self, bool updateMipmaps, bool makeNoLongerReadable) { }

	public static Texture2D get_blackTexture() { }

	private static nint get_blackTexture_Injected() { }

	[NativeName("GetTextureFormat")]
	public TextureFormat get_format() { }

	private static TextureFormat get_format_Injected(nint _unity_self) { }

	public override bool get_isReadable() { }

	private static bool get_isReadable_Injected(nint _unity_self) { }

	public static Texture2D get_whiteTexture() { }

	private static nint get_whiteTexture_Injected() { }

	private ulong GetDataSize() { }

	private static ulong GetDataSize_Injected(nint _unity_self) { }

	[ExcludeFromDocs]
	public Color GetPixelBilinear(float u, float v) { }

	[NativeName("GetPixelBilinear")]
	private Color GetPixelBilinearImpl(int image, int mip, float u, float v) { }

	private static void GetPixelBilinearImpl_Injected(nint _unity_self, int image, int mip, float u, float v, out Color ret) { }

	[ExcludeFromDocs]
	public Color32[] GetPixels32() { }

	[FreeFunction("Texture2DScripting::GetPixels32", HasExplicitThis = True, ThrowsException = True)]
	public Color32[] GetPixels32(int miplevel) { }

	private static Color32[] GetPixels32_Injected(nint _unity_self, int miplevel) { }

	public NativeArray<T> GetRawTextureData() { }

	private nint GetWritableImageData(int mipLevel = null) { }

	private static void Internal_Create(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, nint nativeTex, bool ignoreMipmapLimit, string mipmapLimitGroupName) { }

	[FreeFunction("Texture2DScripting::Create")]
	private static bool Internal_CreateImpl(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, nint nativeTex, bool ignoreMipmapLimit, string mipmapLimitGroupName) { }

	private static bool Internal_CreateImpl_Injected(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, nint nativeTex, bool ignoreMipmapLimit, ref ManagedSpanWrapper mipmapLimitGroupName) { }

	public void LoadRawTextureData(byte[] data) { }

	[FreeFunction(Name = "Texture2DScripting::LoadRawData", HasExplicitThis = True)]
	private bool LoadRawTextureDataImplArray(byte[] data) { }

	private static bool LoadRawTextureDataImplArray_Injected(nint _unity_self, ref ManagedSpanWrapper data) { }

	public void ReadPixels(Rect source, int destX, int destY, bool recalculateMipMaps) { }

	[ExcludeFromDocs]
	public void ReadPixels(Rect source, int destX, int destY) { }

	[FreeFunction(Name = "Texture2DScripting::ReadPixels", HasExplicitThis = True)]
	private void ReadPixelsImpl(Rect source, int destX, int destY, bool recalculateMipMaps) { }

	private static void ReadPixelsImpl_Injected(nint _unity_self, in Rect source, int destX, int destY, bool recalculateMipMaps) { }

	public bool Reinitialize(int width, int height, TextureFormat format, bool hasMipMap) { }

	public bool Reinitialize(int width, int height) { }

	[NativeName("Reinitialize")]
	private bool ReinitializeImpl(int width, int height) { }

	private static bool ReinitializeImpl_Injected(nint _unity_self, int width, int height) { }

	[FreeFunction(Name = "Texture2DScripting::ReinitializeWithTextureFormat", HasExplicitThis = True)]
	private bool ReinitializeWithTextureFormatImpl(int width, int height, TextureFormat textureFormat, bool hasMipMap) { }

	private static bool ReinitializeWithTextureFormatImpl_Injected(nint _unity_self, int width, int height, TextureFormat textureFormat, bool hasMipMap) { }

	[FreeFunction("Texture2DScripting::SetAllPixels32", HasExplicitThis = True, ThrowsException = True)]
	private void SetAllPixels32(Color32[] colors, int miplevel) { }

	private static void SetAllPixels32_Injected(nint _unity_self, ref ManagedSpanWrapper colors, int miplevel) { }

	[ExcludeFromDocs]
	public void SetPixel(int x, int y, Color color) { }

	public void SetPixelData(T[] data, int mipLevel, int sourceDataStartIndex = null) { }

	[FreeFunction(Name = "Texture2DScripting::SetPixelDataSpan", HasExplicitThis = True, ThrowsException = True)]
	private bool SetPixelDataImplSpan(Span<byte> data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex = null) { }

	private static bool SetPixelDataImplSpan_Injected(nint _unity_self, ref ManagedSpanWrapper data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex) { }

	[NativeName("SetPixel")]
	private void SetPixelImpl(int image, int mip, int x, int y, Color color) { }

	private static void SetPixelImpl_Injected(nint _unity_self, int image, int mip, int x, int y, in Color color) { }

	[ExcludeFromDocs]
	public void SetPixels(Color[] colors) { }

	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, int miplevel) { }

	[ExcludeFromDocs]
	public void SetPixels32(Color32[] colors) { }

	public void SetPixels32(Color32[] colors, int miplevel) { }

	[FreeFunction(Name = "Texture2DScripting::SetPixels", HasExplicitThis = True, ThrowsException = True)]
	private void SetPixelsImpl(int x, int y, int w, int h, Color[] pixel, int miplevel, int frame) { }

	private static void SetPixelsImpl_Injected(nint _unity_self, int x, int y, int w, int h, ref ManagedSpanWrapper pixel, int miplevel, int frame) { }

	internal bool ValidateFormat(GraphicsFormat format, int width, int height) { }

	internal bool ValidateFormat(TextureFormat format, int width, int height) { }

}

