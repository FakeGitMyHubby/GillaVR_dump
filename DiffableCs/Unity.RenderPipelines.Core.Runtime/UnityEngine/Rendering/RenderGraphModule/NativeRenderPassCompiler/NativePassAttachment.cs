namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal struct NativePassAttachment
{
	public readonly ResourceHandle handle; //Field offset: 0x0
	public readonly RenderBufferLoadAction loadAction; //Field offset: 0xC
	public readonly RenderBufferStoreAction storeAction; //Field offset: 0x10
	public readonly bool memoryless; //Field offset: 0x14
	public readonly int mipLevel; //Field offset: 0x18
	public readonly int depthSlice; //Field offset: 0x1C

	public NativePassAttachment(in ResourceHandle handle, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, bool memoryless, int mipLevel, int depthSlice) { }

}

