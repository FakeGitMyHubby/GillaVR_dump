namespace UnityEngine;

public sealed class Texture2D : Texture
{
	public struct MeshData
	{
		internal nint m_Ptr; //Field offset: 0x0

	}


	public static Texture2D blackTexture
	{
		 get { } //Length: 96
	}

	public TextureFormat format
	{
		 get { } //Length: 120
	}

	public override bool isReadable
	{
		 get { } //Length: 120
	}

	public static Texture2D whiteTexture
	{
		 get { } //Length: 96
	}

	public Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear) { }

	public Texture2D(int width, int height, GraphicsFormat format, TextureCreationFlags flags) { }

	public Texture2D(int width, int height, DefaultFormat format, TextureCreationFlags flags) { }

	internal Texture2D(int width, int height, GraphicsFormat format, TextureCreationFlags flags, int mipCount, nint nativeTex, MipmapLimitDescriptor mipmapLimitDescriptor) { }

	public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain, bool linear) { }

	public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain) { }

	internal Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear, nint nativeTex, bool createUninitialized, MipmapLimitDescriptor mipmapLimitDescriptor) { }

	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	public void Apply(bool updateMipmaps) { }

	public void Apply() { }

	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	private static void ApplyImpl_Injected(nint _unity_self, bool updateMipmaps, bool makeNoLongerReadable) { }

	public static Texture2D get_blackTexture() { }

	private static nint get_blackTexture_Injected() { }

	public TextureFormat get_format() { }

	private static TextureFormat get_format_Injected(nint _unity_self) { }

	public override bool get_isReadable() { }

	private static bool get_isReadable_Injected(nint _unity_self) { }

	public static Texture2D get_whiteTexture() { }

	private static nint get_whiteTexture_Injected() { }

	private ulong GetDataSize() { }

	private static ulong GetDataSize_Injected(nint _unity_self) { }

	public Color GetPixelBilinear(float u, float v) { }

	private Color GetPixelBilinearImpl(int image, int mip, float u, float v) { }

	private static void GetPixelBilinearImpl_Injected(nint _unity_self, int image, int mip, float u, float v, out Color ret) { }

	public Color32[] GetPixels32() { }

	public Color32[] GetPixels32(int miplevel) { }

	private static Color32[] GetPixels32_Injected(nint _unity_self, int miplevel) { }

	public NativeArray<T> GetRawTextureData() { }

	private nint GetWritableImageData(int mipLevel = null) { }

	private static void Internal_Create(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, nint nativeTex, bool ignoreMipmapLimit, string mipmapLimitGroupName) { }

	private static bool Internal_CreateImpl(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, nint nativeTex, bool ignoreMipmapLimit, string mipmapLimitGroupName) { }

	private static bool Internal_CreateImpl_Injected(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, nint nativeTex, bool ignoreMipmapLimit, ref ManagedSpanWrapper mipmapLimitGroupName) { }

	public void LoadRawTextureData(byte[] data) { }

	private bool LoadRawTextureDataImplArray(byte[] data) { }

	private static bool LoadRawTextureDataImplArray_Injected(nint _unity_self, ref ManagedSpanWrapper data) { }

	public void ReadPixels(Rect source, int destX, int destY, bool recalculateMipMaps) { }

	public void ReadPixels(Rect source, int destX, int destY) { }

	private void ReadPixelsImpl(Rect source, int destX, int destY, bool recalculateMipMaps) { }

	private static void ReadPixelsImpl_Injected(nint _unity_self, in Rect source, int destX, int destY, bool recalculateMipMaps) { }

	public bool Reinitialize(int width, int height, TextureFormat format, bool hasMipMap) { }

	public bool Reinitialize(int width, int height) { }

	private bool ReinitializeImpl(int width, int height) { }

	private static bool ReinitializeImpl_Injected(nint _unity_self, int width, int height) { }

	private bool ReinitializeWithTextureFormatImpl(int width, int height, TextureFormat textureFormat, bool hasMipMap) { }

	private static bool ReinitializeWithTextureFormatImpl_Injected(nint _unity_self, int width, int height, TextureFormat textureFormat, bool hasMipMap) { }

	private void SetAllPixels32(Color32[] colors, int miplevel) { }

	private static void SetAllPixels32_Injected(nint _unity_self, ref ManagedSpanWrapper colors, int miplevel) { }

	public void SetPixel(int x, int y, Color color) { }

	public void SetPixelData(T[] data, int mipLevel, int sourceDataStartIndex = null) { }

	private bool SetPixelDataImplSpan(Span<byte> data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex = null) { }

	private static bool SetPixelDataImplSpan_Injected(nint _unity_self, ref ManagedSpanWrapper data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex) { }

	private void SetPixelImpl(int image, int mip, int x, int y, Color color) { }

	private static void SetPixelImpl_Injected(nint _unity_self, int image, int mip, int x, int y, in Color color) { }

	public void SetPixels(Color[] colors) { }

	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, int miplevel) { }

	public void SetPixels32(Color32[] colors) { }

	public void SetPixels32(Color32[] colors, int miplevel) { }

	private void SetPixelsImpl(int x, int y, int w, int h, Color[] pixel, int miplevel, int frame) { }

	private static void SetPixelsImpl_Injected(nint _unity_self, int x, int y, int w, int h, ref ManagedSpanWrapper pixel, int miplevel, int frame) { }

	internal bool ValidateFormat(GraphicsFormat format, int width, int height) { }

	internal bool ValidateFormat(TextureFormat format, int width, int height) { }

}

