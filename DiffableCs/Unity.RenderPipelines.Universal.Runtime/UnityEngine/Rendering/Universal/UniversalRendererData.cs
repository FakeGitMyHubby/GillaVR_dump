namespace UnityEngine.Rendering.Universal;

[ExcludeFromPreset]
[ReloadGroup]
public class UniversalRendererData : ScriptableRendererData, AlignOfHelper<GPUInstanceIndex>
{
	private const int k_LatestAssetVersion = null; //Field offset: 0x0
	[Obsolete("Moved to UniversalRenderPipelineRuntimeXRResources on GraphicsSettings. #from(2023.3)")]
	public XRSystemData xrSystemData; //Field offset: 0x48
	public PostProcessData postProcessData; //Field offset: 0x50
	[SerializeField]
	private int m_AssetVersion; //Field offset: 0x58
	[SerializeField]
	private LayerMask m_PrepassLayerMask; //Field offset: 0x5C
	[SerializeField]
	private LayerMask m_OpaqueLayerMask; //Field offset: 0x60
	[SerializeField]
	private LayerMask m_TransparentLayerMask; //Field offset: 0x64
	[SerializeField]
	private StencilStateData m_DefaultStencilState; //Field offset: 0x68
	[SerializeField]
	private bool m_ShadowTransparentReceive; //Field offset: 0x70
	[SerializeField]
	private RenderingMode m_RenderingMode; //Field offset: 0x74
	[SerializeField]
	private DepthPrimingMode m_DepthPrimingMode; //Field offset: 0x78
	[SerializeField]
	private CopyDepthMode m_CopyDepthMode; //Field offset: 0x7C
	[SerializeField]
	private DepthFormat m_DepthAttachmentFormat; //Field offset: 0x80
	[SerializeField]
	private DepthFormat m_DepthTextureFormat; //Field offset: 0x84
	[SerializeField]
	private bool m_AccurateGbufferNormals; //Field offset: 0x88
	[SerializeField]
	private IntermediateTextureMode m_IntermediateTextureMode; //Field offset: 0x8C
	[SerializeField]
	private bool m_TileOnlyMode; //Field offset: 0x90
	private bool m_StripShadowsOffVariants; //Field offset: 0x91
	private bool m_StripAdditionalLightOffVariants; //Field offset: 0x92

	public bool accurateGbufferNormals
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public CopyDepthMode copyDepthMode
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public StencilStateData defaultStencilState
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public DepthFormat depthAttachmentFormat
	{
		 get { } //Length: 148
		 set { } //Length: 196
	}

	public DepthPrimingMode depthPrimingMode
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public DepthFormat depthTextureFormat
	{
		 get { } //Length: 256
		 set { } //Length: 16
	}

	public IntermediateTextureMode intermediateTextureMode
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public LayerMask opaqueLayerMask
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public LayerMask prepassLayerMask
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public RenderingMode renderingMode
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public bool shadowTransparentReceive
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	internal override bool stripAdditionalLightOffVariants
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal override bool stripShadowsOffVariants
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool tileOnlyMode
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public LayerMask transparentLayerMask
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public bool usesClusterLightLoop
	{
		 get { } //Length: 20
	}

	public bool usesDeferredLighting
	{
		 get { } //Length: 20
	}

	public UniversalRendererData() { }

	protected override ScriptableRenderer Create() { }

	public bool get_accurateGbufferNormals() { }

	public CopyDepthMode get_copyDepthMode() { }

	public StencilStateData get_defaultStencilState() { }

	public DepthFormat get_depthAttachmentFormat() { }

	public DepthPrimingMode get_depthPrimingMode() { }

	public DepthFormat get_depthTextureFormat() { }

	public IntermediateTextureMode get_intermediateTextureMode() { }

	public LayerMask get_opaqueLayerMask() { }

	public LayerMask get_prepassLayerMask() { }

	public RenderingMode get_renderingMode() { }

	public bool get_shadowTransparentReceive() { }

	internal override bool get_stripAdditionalLightOffVariants() { }

	internal override bool get_stripShadowsOffVariants() { }

	public bool get_tileOnlyMode() { }

	public LayerMask get_transparentLayerMask() { }

	public bool get_usesClusterLightLoop() { }

	public bool get_usesDeferredLighting() { }

	protected override void OnEnable() { }

	private void ReloadAllNullProperties() { }

	public void set_accurateGbufferNormals(bool value) { }

	public void set_copyDepthMode(CopyDepthMode value) { }

	public void set_defaultStencilState(StencilStateData value) { }

	public void set_depthAttachmentFormat(DepthFormat value) { }

	public void set_depthPrimingMode(DepthPrimingMode value) { }

	public void set_depthTextureFormat(DepthFormat value) { }

	public void set_intermediateTextureMode(IntermediateTextureMode value) { }

	public void set_opaqueLayerMask(LayerMask value) { }

	public void set_prepassLayerMask(LayerMask value) { }

	public void set_renderingMode(RenderingMode value) { }

	public void set_shadowTransparentReceive(bool value) { }

	internal override void set_stripAdditionalLightOffVariants(bool value) { }

	internal override void set_stripShadowsOffVariants(bool value) { }

	public void set_tileOnlyMode(bool value) { }

	public void set_transparentLayerMask(LayerMask value) { }

	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

