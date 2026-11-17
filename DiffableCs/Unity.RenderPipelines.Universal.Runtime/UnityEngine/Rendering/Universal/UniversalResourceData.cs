namespace UnityEngine.Rendering.Universal;

public class UniversalResourceData : UniversalResourceDataBase
{
	[CompilerGenerated]
	private ActiveID <activeColorID>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private ActiveID <activeDepthID>k__BackingField; //Field offset: 0x18
	private TextureHandle _backBufferColor; //Field offset: 0x1C
	private TextureHandle _backBufferDepth; //Field offset: 0x2C
	private TextureHandle _cameraColor; //Field offset: 0x3C
	private TextureHandle _cameraDepth; //Field offset: 0x4C
	private TextureHandle _mainShadowsTexture; //Field offset: 0x5C
	private TextureHandle _additionalShadowsTexture; //Field offset: 0x6C
	private TextureHandle[] _gBuffer; //Field offset: 0x80
	private TextureHandle _cameraOpaqueTexture; //Field offset: 0x88
	private TextureHandle _cameraDepthTexture; //Field offset: 0x98
	private TextureHandle _cameraNormalsTexture; //Field offset: 0xA8
	private TextureHandle _motionVectorColor; //Field offset: 0xB8
	private TextureHandle _motionVectorDepth; //Field offset: 0xC8
	private TextureHandle _internalColorLut; //Field offset: 0xD8
	private TextureHandle _bloom; //Field offset: 0xE8
	private TextureHandle _afterPostProcessColor; //Field offset: 0xF8
	private TextureHandle _overlayUITexture; //Field offset: 0x108
	private TextureHandle _renderingLayersTexture; //Field offset: 0x118
	private TextureHandle[] _dBuffer; //Field offset: 0x128
	private TextureHandle _dBufferDepth; //Field offset: 0x130
	private TextureHandle _ssaoTexture; //Field offset: 0x140
	private TextureHandle _irradianceTexture; //Field offset: 0x150
	private TextureHandle _stpDebugView; //Field offset: 0x160
	private TextureHandle _destinationCameraColor; //Field offset: 0x170

	internal ActiveID activeColorID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TextureHandle activeColorTexture
	{
		 get { } //Length: 244
	}

	internal ActiveID activeDepthID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TextureHandle activeDepthTexture
	{
		 get { } //Length: 244
	}

	public TextureHandle additionalShadowsTexture
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	[Obsolete("AfterPostProcessColor has never been implemented. Use cameraColor instead.", False)]
	public TextureHandle afterPostProcessColor
	{
		 get { } //Length: 8
		internal set { } //Length: 44
	}

	public TextureHandle backBufferColor
	{
		 get { } //Length: 8
		internal set { } //Length: 48
	}

	public TextureHandle backBufferDepth
	{
		 get { } //Length: 8
		internal set { } //Length: 48
	}

	internal TextureHandle bloom
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public TextureHandle cameraColor
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public TextureHandle cameraDepth
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public TextureHandle cameraDepthTexture
	{
		 get { } //Length: 8
		internal set { } //Length: 44
	}

	public TextureHandle cameraNormalsTexture
	{
		 get { } //Length: 8
		internal set { } //Length: 44
	}

	public TextureHandle cameraOpaqueTexture
	{
		 get { } //Length: 8
		internal set { } //Length: 44
	}

	public TextureHandle[] dBuffer
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public TextureHandle dBufferDepth
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	internal TextureHandle destinationCameraColor
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public TextureHandle[] gBuffer
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public TextureHandle internalColorLut
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	internal TextureHandle irradianceTexture
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public bool isActiveTargetBackBuffer
	{
		 get { } //Length: 140
	}

	public TextureHandle mainShadowsTexture
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public TextureHandle motionVectorColor
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public TextureHandle motionVectorDepth
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public TextureHandle overlayUITexture
	{
		 get { } //Length: 8
		internal set { } //Length: 44
	}

	public TextureHandle renderingLayersTexture
	{
		 get { } //Length: 8
		internal set { } //Length: 44
	}

	public TextureHandle ssaoTexture
	{
		 get { } //Length: 8
		internal set { } //Length: 44
	}

	internal TextureHandle stpDebugView
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public UniversalResourceData() { }

	[CompilerGenerated]
	internal ActiveID get_activeColorID() { }

	public TextureHandle get_activeColorTexture() { }

	[CompilerGenerated]
	internal ActiveID get_activeDepthID() { }

	public TextureHandle get_activeDepthTexture() { }

	public TextureHandle get_additionalShadowsTexture() { }

	public TextureHandle get_afterPostProcessColor() { }

	public TextureHandle get_backBufferColor() { }

	public TextureHandle get_backBufferDepth() { }

	internal TextureHandle get_bloom() { }

	public TextureHandle get_cameraColor() { }

	public TextureHandle get_cameraDepth() { }

	public TextureHandle get_cameraDepthTexture() { }

	public TextureHandle get_cameraNormalsTexture() { }

	public TextureHandle get_cameraOpaqueTexture() { }

	public TextureHandle[] get_dBuffer() { }

	public TextureHandle get_dBufferDepth() { }

	internal TextureHandle get_destinationCameraColor() { }

	public TextureHandle[] get_gBuffer() { }

	public TextureHandle get_internalColorLut() { }

	internal TextureHandle get_irradianceTexture() { }

	public bool get_isActiveTargetBackBuffer() { }

	public TextureHandle get_mainShadowsTexture() { }

	public TextureHandle get_motionVectorColor() { }

	public TextureHandle get_motionVectorDepth() { }

	public TextureHandle get_overlayUITexture() { }

	public TextureHandle get_renderingLayersTexture() { }

	public TextureHandle get_ssaoTexture() { }

	internal TextureHandle get_stpDebugView() { }

	public override void Reset() { }

	[CompilerGenerated]
	internal void set_activeColorID(ActiveID value) { }

	[CompilerGenerated]
	internal void set_activeDepthID(ActiveID value) { }

	public void set_additionalShadowsTexture(TextureHandle value) { }

	internal void set_afterPostProcessColor(TextureHandle value) { }

	internal void set_backBufferColor(TextureHandle value) { }

	internal void set_backBufferDepth(TextureHandle value) { }

	internal void set_bloom(TextureHandle value) { }

	public void set_cameraColor(TextureHandle value) { }

	public void set_cameraDepth(TextureHandle value) { }

	internal void set_cameraDepthTexture(TextureHandle value) { }

	internal void set_cameraNormalsTexture(TextureHandle value) { }

	internal void set_cameraOpaqueTexture(TextureHandle value) { }

	public void set_dBuffer(TextureHandle[] value) { }

	public void set_dBufferDepth(TextureHandle value) { }

	internal void set_destinationCameraColor(TextureHandle value) { }

	public void set_gBuffer(TextureHandle[] value) { }

	public void set_internalColorLut(TextureHandle value) { }

	internal void set_irradianceTexture(TextureHandle value) { }

	public void set_mainShadowsTexture(TextureHandle value) { }

	public void set_motionVectorColor(TextureHandle value) { }

	public void set_motionVectorDepth(TextureHandle value) { }

	internal void set_overlayUITexture(TextureHandle value) { }

	internal void set_renderingLayersTexture(TextureHandle value) { }

	internal void set_ssaoTexture(TextureHandle value) { }

	internal void set_stpDebugView(TextureHandle value) { }

	public void SwitchActiveTexturesToBackbuffer() { }

}

