namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/Texture3D.h")]
public sealed class Texture3D : Texture
{

	public override bool isReadable
	{
		 get { } //Length: 120
	}

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount, nint nativeTex, bool createUninitialized) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, nint nativeTex) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool createUninitialized) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount, nint nativeTex) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain) { }

	[ExcludeFromDocs]
	public void Apply() { }

	[ExcludeFromDocs]
	public void Apply(bool updateMipmaps) { }

	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[FreeFunction(Name = "Texture3DScripting::Apply", HasExplicitThis = True)]
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	private static void ApplyImpl_Injected(nint _unity_self, bool updateMipmaps, bool makeNoLongerReadable) { }

	public override bool get_isReadable() { }

	private static bool get_isReadable_Injected(nint _unity_self) { }

	public NativeArray<T> GetPixelData(int mipLevel) { }

	private nint GetWritableImageData(int depthSlice = null, int mipLevel = null) { }

	private static void Internal_Create(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, nint nativeTex) { }

	[FreeFunction("Texture3DScripting::Create")]
	private static bool Internal_CreateImpl(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, nint nativeTex) { }

	public void SetPixel(int x, int y, int z, Color color, int mipLevel) { }

	[NativeName("SetPixel")]
	private void SetPixelImpl(int mip, int x, int y, int z, Color color) { }

	private static void SetPixelImpl_Injected(nint _unity_self, int mip, int x, int y, int z, in Color color) { }

	[FreeFunction(Name = "Texture3DScripting::SetPixels", HasExplicitThis = True, ThrowsException = True)]
	public void SetPixels(Color[] colors, int miplevel) { }

	private static void SetPixels_Injected(nint _unity_self, ref ManagedSpanWrapper colors, int miplevel) { }

	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }

}

