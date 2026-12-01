namespace UnityEngine.Rendering;

public struct RTHandleAllocInfo
{
	private int <slices>k__BackingField; //Field offset: 0x0
	private GraphicsFormat <format>k__BackingField; //Field offset: 0x4
	private FilterMode <filterMode>k__BackingField; //Field offset: 0x8
	private TextureWrapMode <wrapModeU>k__BackingField; //Field offset: 0xC
	private TextureWrapMode <wrapModeV>k__BackingField; //Field offset: 0x10
	private TextureWrapMode <wrapModeW>k__BackingField; //Field offset: 0x14
	private TextureDimension <dimension>k__BackingField; //Field offset: 0x18
	private bool <enableRandomWrite>k__BackingField; //Field offset: 0x1C
	private bool <useMipMap>k__BackingField; //Field offset: 0x1D
	private bool <autoGenerateMips>k__BackingField; //Field offset: 0x1E
	private bool <isShadowMap>k__BackingField; //Field offset: 0x1F
	private int <anisoLevel>k__BackingField; //Field offset: 0x20
	private float <mipMapBias>k__BackingField; //Field offset: 0x24
	private MSAASamples <msaaSamples>k__BackingField; //Field offset: 0x28
	private bool <bindTextureMS>k__BackingField; //Field offset: 0x2C
	private bool <useDynamicScale>k__BackingField; //Field offset: 0x2D
	private bool <useDynamicScaleExplicit>k__BackingField; //Field offset: 0x2E
	private RenderTextureMemoryless <memoryless>k__BackingField; //Field offset: 0x30
	private VRTextureUsage <vrUsage>k__BackingField; //Field offset: 0x34
	private bool <enableShadingRate>k__BackingField; //Field offset: 0x38
	private string <name>k__BackingField; //Field offset: 0x40

	public int anisoLevel
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool autoGenerateMips
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool bindTextureMS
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
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool enableShadingRate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FilterMode filterMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public GraphicsFormat format
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool isShadowMap
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RenderTextureMemoryless memoryless
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float mipMapBias
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MSAASamples msaaSamples
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int slices
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool useDynamicScale
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool useDynamicScaleExplicit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool useMipMap
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VRTextureUsage vrUsage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextureWrapMode wrapModeU
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextureWrapMode wrapModeV
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextureWrapMode wrapModeW
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RTHandleAllocInfo(string name = null) { }

	public int get_anisoLevel() { }

	public bool get_autoGenerateMips() { }

	public bool get_bindTextureMS() { }

	public TextureDimension get_dimension() { }

	public bool get_enableRandomWrite() { }

	public bool get_enableShadingRate() { }

	public FilterMode get_filterMode() { }

	public GraphicsFormat get_format() { }

	public bool get_isShadowMap() { }

	public RenderTextureMemoryless get_memoryless() { }

	public float get_mipMapBias() { }

	public MSAASamples get_msaaSamples() { }

	public string get_name() { }

	public int get_slices() { }

	public bool get_useDynamicScale() { }

	public bool get_useDynamicScaleExplicit() { }

	public bool get_useMipMap() { }

	public VRTextureUsage get_vrUsage() { }

	public TextureWrapMode get_wrapModeU() { }

	public TextureWrapMode get_wrapModeV() { }

	public TextureWrapMode get_wrapModeW() { }

	public void set_anisoLevel(int value) { }

	public void set_autoGenerateMips(bool value) { }

	public void set_bindTextureMS(bool value) { }

	public void set_dimension(TextureDimension value) { }

	public void set_enableRandomWrite(bool value) { }

	public void set_enableShadingRate(bool value) { }

	public void set_filterMode(FilterMode value) { }

	public void set_format(GraphicsFormat value) { }

	public void set_isShadowMap(bool value) { }

	public void set_memoryless(RenderTextureMemoryless value) { }

	public void set_mipMapBias(float value) { }

	public void set_msaaSamples(MSAASamples value) { }

	public void set_name(string value) { }

	public void set_slices(int value) { }

	public void set_useDynamicScale(bool value) { }

	public void set_useDynamicScaleExplicit(bool value) { }

	public void set_useMipMap(bool value) { }

	public void set_vrUsage(VRTextureUsage value) { }

	public void set_wrapModeU(TextureWrapMode value) { }

	public void set_wrapModeV(TextureWrapMode value) { }

	public void set_wrapModeW(TextureWrapMode value) { }

}

