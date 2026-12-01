namespace UnityEngine.Rendering.RenderGraphModule;

public class RenderGraphDefaultResources
{
	private RTHandle m_BlackTexture2D; //Field offset: 0x10
	private RTHandle m_WhiteTexture2D; //Field offset: 0x18
	private RTHandle m_ShadowTexture2D; //Field offset: 0x20
	private TextureHandle <blackTexture>k__BackingField; //Field offset: 0x28
	private TextureHandle <whiteTexture>k__BackingField; //Field offset: 0x38
	private TextureHandle <clearTextureXR>k__BackingField; //Field offset: 0x48
	private TextureHandle <magentaTextureXR>k__BackingField; //Field offset: 0x58
	private TextureHandle <blackTextureXR>k__BackingField; //Field offset: 0x68
	private TextureHandle <blackTextureArrayXR>k__BackingField; //Field offset: 0x78
	private TextureHandle <blackUIntTextureXR>k__BackingField; //Field offset: 0x88
	private TextureHandle <blackTexture3DXR>k__BackingField; //Field offset: 0x98
	private TextureHandle <whiteTextureXR>k__BackingField; //Field offset: 0xA8
	private TextureHandle <defaultShadowTexture>k__BackingField; //Field offset: 0xB8

	public TextureHandle blackTexture
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public TextureHandle blackTexture3DXR
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public TextureHandle blackTextureArrayXR
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public TextureHandle blackTextureXR
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public TextureHandle blackUIntTextureXR
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public TextureHandle clearTextureXR
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public TextureHandle defaultShadowTexture
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public TextureHandle magentaTextureXR
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public TextureHandle whiteTexture
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public TextureHandle whiteTextureXR
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	internal RenderGraphDefaultResources() { }

	internal void Cleanup() { }

	public TextureHandle get_blackTexture() { }

	public TextureHandle get_blackTexture3DXR() { }

	public TextureHandle get_blackTextureArrayXR() { }

	public TextureHandle get_blackTextureXR() { }

	public TextureHandle get_blackUIntTextureXR() { }

	public TextureHandle get_clearTextureXR() { }

	public TextureHandle get_defaultShadowTexture() { }

	public TextureHandle get_magentaTextureXR() { }

	public TextureHandle get_whiteTexture() { }

	public TextureHandle get_whiteTextureXR() { }

	private void InitDefaultResourcesIfNeeded() { }

	internal void InitializeForRendering(RenderGraph renderGraph) { }

	private void set_blackTexture(TextureHandle value) { }

	private void set_blackTexture3DXR(TextureHandle value) { }

	private void set_blackTextureArrayXR(TextureHandle value) { }

	private void set_blackTextureXR(TextureHandle value) { }

	private void set_blackUIntTextureXR(TextureHandle value) { }

	private void set_clearTextureXR(TextureHandle value) { }

	private void set_defaultShadowTexture(TextureHandle value) { }

	private void set_magentaTextureXR(TextureHandle value) { }

	private void set_whiteTexture(TextureHandle value) { }

	private void set_whiteTextureXR(TextureHandle value) { }

}

