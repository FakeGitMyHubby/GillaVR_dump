namespace UnityEngine.Rendering.RenderGraphModule;

[IsReadOnly]
internal struct TextureAccess
{
	public readonly TextureHandle textureHandle; //Field offset: 0x0
	public readonly int mipLevel; //Field offset: 0x10
	public readonly int depthSlice; //Field offset: 0x14
	public readonly AccessFlags flags; //Field offset: 0x18

	public TextureAccess(in TextureHandle handle, AccessFlags flags, int mipLevel, int depthSlice) { }

	public TextureAccess(in TextureAccess access, in TextureHandle handle) { }

}

