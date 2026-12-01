namespace UnityEngine.Rendering.RenderGraphModule;

public struct RenderGraphContext : IEquatable<VolumeParameter<AnimationCurve>>
{
	private InternalRenderGraphContext wrappedContext; //Field offset: 0x0

	public CommandBuffer cmd
	{
		 get { } //Length: 24
	}

	public RenderGraphDefaultResources defaultResources
	{
		 get { } //Length: 24
	}

	public ScriptableRenderContext renderContext
	{
		 get { } //Length: 24
	}

	public RenderGraphObjectPool renderGraphPool
	{
		 get { } //Length: 24
	}

	public void FromInternalContext(InternalRenderGraphContext context) { }

	public CommandBuffer get_cmd() { }

	public RenderGraphDefaultResources get_defaultResources() { }

	public ScriptableRenderContext get_renderContext() { }

	public RenderGraphObjectPool get_renderGraphPool() { }

	public TextureUVOrigin GetTextureUVOrigin(in TextureHandle textureHandle) { }

	private TextureUVOrigin UnityEngine.Rendering.RenderGraphModule.IDerivedRendergraphContext.GetTextureUVOrigin(in TextureHandle textureHandle) { }

}

