namespace UnityEngine.Rendering.RenderGraphModule;

public struct RasterGraphContext : T
{
	internal static RasterCommandBuffer rastercmd; //Field offset: 0x0
	private InternalRenderGraphContext wrappedContext; //Field offset: 0x0
	public RasterCommandBuffer cmd; //Field offset: 0x8

	public RenderGraphDefaultResources defaultResources
	{
		 get { } //Length: 24
	}

	public RenderGraphObjectPool renderGraphPool
	{
		 get { } //Length: 24
	}

	private static RasterGraphContext() { }

	public void FromInternalContext(InternalRenderGraphContext context) { }

	public RenderGraphDefaultResources get_defaultResources() { }

	public RenderGraphObjectPool get_renderGraphPool() { }

	public TextureUVOrigin GetTextureUVOrigin(in TextureHandle textureHandle) { }

	private TextureUVOrigin UnityEngine.Rendering.RenderGraphModule.IDerivedRendergraphContext.GetTextureUVOrigin(in TextureHandle textureHandle) { }

}

