namespace UnityEngine.Rendering.RenderGraphModule;

public interface IRenderAttachmentRenderGraphBuilder : T, IEquatable<VolumeParameter<BloomFilterMode>>
{

	public TextureHandle SetRandomAccessAttachment(TextureHandle tex, int index, AccessFlags flags = null) { }

	public void SetRenderAttachment(TextureHandle tex, int index, AccessFlags flags = null) { }

	public void SetRenderAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	public void SetRenderAttachmentDepth(TextureHandle tex, AccessFlags flags = null) { }

	public void SetRenderAttachmentDepth(TextureHandle tex, AccessFlags flags, int mipLevel, int depthSlice) { }

	public BufferHandle UseBufferRandomAccess(BufferHandle tex, int index, AccessFlags flags = null) { }

	public BufferHandle UseBufferRandomAccess(BufferHandle tex, int index, bool preserveCounterValue, AccessFlags flags = null) { }

}

