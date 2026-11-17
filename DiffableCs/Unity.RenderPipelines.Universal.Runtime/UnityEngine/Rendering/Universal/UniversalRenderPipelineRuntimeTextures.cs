namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "R: Runtime Textures", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class UniversalRenderPipelineRuntimeTextures : T, AlignOfHelper<LODGroupCullingData>
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[ResourcePath("Textures/BlueNoise64/L/LDR_LLL1_0.png", 0)]
	[SerializeField]
	private Texture2D m_BlueNoise64LTex; //Field offset: 0x18
	[ResourcePath("Textures/BayerMatrix.png", 0)]
	[SerializeField]
	private Texture2D m_BayerMatrixTex; //Field offset: 0x20
	[ResourcePath("Textures/DebugFont.tga", 0)]
	[SerializeField]
	private Texture2D m_DebugFontTex; //Field offset: 0x28
	private Texture2D m_StencilDitherTex; //Field offset: 0x30

	public Texture2D bayerMatrixTex
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Texture2D blueNoise64LTex
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Texture2D debugFontTexture
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Texture2D stencilDitherTex
	{
		 get { } //Length: 360
	}

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	public int version
	{
		 get { } //Length: 8
	}

	public UniversalRenderPipelineRuntimeTextures() { }

	public Texture2D get_bayerMatrixTex() { }

	public Texture2D get_blueNoise64LTex() { }

	public Texture2D get_debugFontTexture() { }

	public Texture2D get_stencilDitherTex() { }

	public int get_version() { }

	public void set_bayerMatrixTex(Texture2D value) { }

	public void set_blueNoise64LTex(Texture2D value) { }

	public void set_debugFontTexture(Texture2D value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

