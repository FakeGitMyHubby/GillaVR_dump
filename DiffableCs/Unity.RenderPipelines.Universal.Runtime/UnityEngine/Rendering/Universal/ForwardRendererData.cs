namespace UnityEngine.Rendering.Universal;

public class ForwardRendererData : ScriptableRendererData
{
	public sealed class MaterialResources
	{
		public Material lit; //Field offset: 0x10
		public Material particleLit; //Field offset: 0x18
		public Material terrainLit; //Field offset: 0x20
		public Material decal; //Field offset: 0x28

		public MaterialResources() { }

	}

	private const string k_ErrorMessage = null; //Field offset: 0x0
	public ShaderResources shaders; //Field offset: 0x48
	public PostProcessData postProcessData; //Field offset: 0x50
	public XRSystemData xrSystemData; //Field offset: 0x58
	private LayerMask m_OpaqueLayerMask; //Field offset: 0x60
	private LayerMask m_TransparentLayerMask; //Field offset: 0x64
	private StencilStateData m_DefaultStencilState; //Field offset: 0x68
	private bool m_ShadowTransparentReceive; //Field offset: 0x70
	private RenderingMode m_RenderingMode; //Field offset: 0x74
	private DepthPrimingMode m_DepthPrimingMode; //Field offset: 0x78
	private bool m_AccurateGbufferNormals; //Field offset: 0x7C
	private bool m_ClusteredRendering; //Field offset: 0x7D
	private TileSize m_TileSize; //Field offset: 0x80

	public bool accurateGbufferNormals
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public StencilStateData defaultStencilState
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public LayerMask opaqueLayerMask
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public RenderingMode renderingMode
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public bool shadowTransparentReceive
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public LayerMask transparentLayerMask
	{
		 get { } //Length: 76
		 set { } //Length: 76
	}

	public ForwardRendererData() { }

	protected override ScriptableRenderer Create() { }

	public bool get_accurateGbufferNormals() { }

	public StencilStateData get_defaultStencilState() { }

	public LayerMask get_opaqueLayerMask() { }

	public RenderingMode get_renderingMode() { }

	public bool get_shadowTransparentReceive() { }

	public LayerMask get_transparentLayerMask() { }

	public void set_accurateGbufferNormals(bool value) { }

	public void set_defaultStencilState(StencilStateData value) { }

	public void set_opaqueLayerMask(LayerMask value) { }

	public void set_renderingMode(RenderingMode value) { }

	public void set_shadowTransparentReceive(bool value) { }

	public void set_transparentLayerMask(LayerMask value) { }

}

