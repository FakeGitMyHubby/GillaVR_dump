namespace UnityEngine.Rendering.RenderGraphModule;

internal interface IDerivedRendergraphContext
{

	public void FromInternalContext(InternalRenderGraphContext context) { }

	public TextureUVOrigin GetTextureUVOrigin(in TextureHandle textureHandle) { }

}

