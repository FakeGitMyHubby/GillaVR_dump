namespace UnityEngine;

public struct RenderTextureDescriptor
{
	private int <width>k__BackingField; //Field offset: 0x0
	private int <height>k__BackingField; //Field offset: 0x4
	private int <msaaSamples>k__BackingField; //Field offset: 0x8
	private int <volumeDepth>k__BackingField; //Field offset: 0xC
	private int <mipCount>k__BackingField; //Field offset: 0x10
	private GraphicsFormat _graphicsFormat; //Field offset: 0x14
	private GraphicsFormat <stencilFormat>k__BackingField; //Field offset: 0x18
	private GraphicsFormat <depthStencilFormat>k__BackingField; //Field offset: 0x1C
	private TextureDimension <dimension>k__BackingField; //Field offset: 0x20
	private ShadowSamplingMode <shadowSamplingMode>k__BackingField; //Field offset: 0x24
	private VRTextureUsage <vrUsage>k__BackingField; //Field offset: 0x28
	private RenderTextureCreationFlags _flags; //Field offset: 0x2C
	private RenderTextureMemoryless <memoryless>k__BackingField; //Field offset: 0x30

	public bool autoGenerateMips
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public bool bindMS
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public RenderTextureFormat colorFormat
	{
		 get { } //Length: 124
		 set { } //Length: 192
	}

	internal bool createdFromScript
	{
		 set { } //Length: 32
	}

	public int depthBufferBits
	{
		 get { } //Length: 92
		 set { } //Length: 44
	}

	public GraphicsFormat depthStencilFormat
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextureDimension dimension
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool enableRandomWrite
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public bool enableShadingRate
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public GraphicsFormat graphicsFormat
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public int height
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RenderTextureMemoryless memoryless
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int mipCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int msaaSamples
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ShadowSamplingMode shadowSamplingMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool sRGB
	{
		 get { } //Length: 92
		 set { } //Length: 164
	}

	public GraphicsFormat stencilFormat
	{
		 set { } //Length: 8
	}

	public bool useDynamicScale
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public bool useDynamicScaleExplicit
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public bool useMipMap
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	public int volumeDepth
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VRTextureUsage vrUsage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int width
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int mipCount) { }

	public RenderTextureDescriptor(int width, int height) { }

	public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat) { }

	public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat) { }

	public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits) { }

	public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits, int mipCount) { }

	public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits, int mipCount, RenderTextureReadWrite readWrite) { }

	public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits) { }

	public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits, int mipCount) { }

	public bool get_autoGenerateMips() { }

	public bool get_bindMS() { }

	public RenderTextureFormat get_colorFormat() { }

	public int get_depthBufferBits() { }

	public GraphicsFormat get_depthStencilFormat() { }

	public TextureDimension get_dimension() { }

	public bool get_enableRandomWrite() { }

	public bool get_enableShadingRate() { }

	public GraphicsFormat get_graphicsFormat() { }

	public int get_height() { }

	public RenderTextureMemoryless get_memoryless() { }

	public int get_mipCount() { }

	public int get_msaaSamples() { }

	public ShadowSamplingMode get_shadowSamplingMode() { }

	public bool get_sRGB() { }

	public bool get_useDynamicScale() { }

	public bool get_useDynamicScaleExplicit() { }

	public bool get_useMipMap() { }

	public int get_volumeDepth() { }

	public VRTextureUsage get_vrUsage() { }

	public int get_width() { }

	public void set_autoGenerateMips(bool value) { }

	public void set_bindMS(bool value) { }

	public void set_colorFormat(RenderTextureFormat value) { }

	internal void set_createdFromScript(bool value) { }

	public void set_depthBufferBits(int value) { }

	public void set_depthStencilFormat(GraphicsFormat value) { }

	public void set_dimension(TextureDimension value) { }

	public void set_enableRandomWrite(bool value) { }

	public void set_enableShadingRate(bool value) { }

	public void set_graphicsFormat(GraphicsFormat value) { }

	public void set_height(int value) { }

	public void set_memoryless(RenderTextureMemoryless value) { }

	public void set_mipCount(int value) { }

	public void set_msaaSamples(int value) { }

	public void set_shadowSamplingMode(ShadowSamplingMode value) { }

	public void set_sRGB(bool value) { }

	public void set_stencilFormat(GraphicsFormat value) { }

	public void set_useDynamicScale(bool value) { }

	public void set_useDynamicScaleExplicit(bool value) { }

	public void set_useMipMap(bool value) { }

	public void set_volumeDepth(int value) { }

	public void set_vrUsage(VRTextureUsage value) { }

	public void set_width(int value) { }

	private void SetOrClearRenderTextureCreationFlag(bool value, RenderTextureCreationFlags flag) { }

}

