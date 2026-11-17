namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("TextureResource ({desc.name})")]
internal class TextureResource
{
	private static int m_TextureCreationIndex; //Field offset: 0x0
	internal TextureUVOriginSelection textureUVOrigin; //Field offset: 0xC8

	public TextureResource() { }

	public override void CreateGraphicsResource() { }

	public override int GetDescHashCode() { }

	public override string GetName() { }

	public override void ReleaseGraphicsResource() { }

	public override void UpdateGraphicsResource() { }

}

