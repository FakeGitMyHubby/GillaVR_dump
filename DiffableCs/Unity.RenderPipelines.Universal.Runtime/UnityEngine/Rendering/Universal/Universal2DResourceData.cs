namespace UnityEngine.Rendering.Universal;

public class Universal2DResourceData : UniversalResourceDataBase
{
	private TextureHandle[][] _lightTextures; //Field offset: 0x18
	private TextureHandle[] _cameraNormalsTexture; //Field offset: 0x20
	private TextureHandle _normalsDepth; //Field offset: 0x28
	private TextureHandle[][] _shadowTextures; //Field offset: 0x38
	private TextureHandle _shadowDepth; //Field offset: 0x40
	private TextureHandle _upscaleTexture; //Field offset: 0x50
	private TextureHandle _cameraSortingLayerTexture; //Field offset: 0x60

	public TextureHandle cameraSortingLayerTexture
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	public TextureHandle[][] lightTextures
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public TextureHandle normalsDepth
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	public TextureHandle[] normalsTexture
	{
		 get { } //Length: 12
		 set { } //Length: 28
	}

	public TextureHandle shadowDepth
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	public TextureHandle[][] shadowTextures
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	internal TextureHandle upscaleTexture
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	public Universal2DResourceData() { }

	private TextureHandle[][] CheckAndGetTextureHandle(ref TextureHandle[][] handle) { }

	private void CheckAndSetTextureHandle(ref TextureHandle[][] handle, in TextureHandle[][] newHandle) { }

	public TextureHandle get_cameraSortingLayerTexture() { }

	public TextureHandle[][] get_lightTextures() { }

	public TextureHandle get_normalsDepth() { }

	public TextureHandle[] get_normalsTexture() { }

	public TextureHandle get_shadowDepth() { }

	public TextureHandle[][] get_shadowTextures() { }

	internal TextureHandle get_upscaleTexture() { }

	public override void Reset() { }

	public void set_cameraSortingLayerTexture(TextureHandle value) { }

	public void set_lightTextures(TextureHandle[][] value) { }

	public void set_normalsDepth(TextureHandle value) { }

	public void set_normalsTexture(TextureHandle[] value) { }

	public void set_shadowDepth(TextureHandle value) { }

	public void set_shadowTextures(TextureHandle[][] value) { }

	internal void set_upscaleTexture(TextureHandle value) { }

}

