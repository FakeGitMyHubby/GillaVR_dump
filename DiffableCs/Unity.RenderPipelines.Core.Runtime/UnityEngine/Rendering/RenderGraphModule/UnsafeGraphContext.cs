namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public class UnsafeGraphContext : T7
{
	internal static UnsafeCommandBuffer unsCmd; //Field offset: 0x0
	private InternalRenderGraphContext wrappedContext; //Field offset: 0x10
	public UnsafeCommandBuffer cmd; //Field offset: 0x18

	public RenderGraphDefaultResources defaultResources
	{
		 get { } //Length: 24
	}

	public RenderGraphObjectPool renderGraphPool
	{
		 get { } //Length: 24
	}

	private static UnsafeGraphContext() { }

	public UnsafeGraphContext() { }

	public void FromInternalContext(InternalRenderGraphContext context) { }

	public RenderGraphDefaultResources get_defaultResources() { }

	public RenderGraphObjectPool get_renderGraphPool() { }

	public TextureUVOrigin GetTextureUVOrigin(in TextureHandle textureHandle) { }

	private TextureUVOrigin UnityEngine.Rendering.RenderGraphModule.IDerivedRendergraphContext.GetTextureUVOrigin(in TextureHandle textureHandle) { }

}

