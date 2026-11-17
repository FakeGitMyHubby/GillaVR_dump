namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "R: 2D Renderer", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
internal class Renderer2DResources : T, AlignOfHelper<InternalMeshRendererSettings>
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[ResourcePath("Shaders/2D/Light2D.shader", 0)]
	[SerializeField]
	private Shader m_LightShader; //Field offset: 0x18
	[ResourcePath("Shaders/2D/Shadow2D-Projected.shader", 0)]
	[SerializeField]
	private Shader m_ProjectedShadowShader; //Field offset: 0x20
	[ResourcePath("Shaders/2D/Shadow2D-Shadow-Sprite.shader", 0)]
	[SerializeField]
	private Shader m_SpriteShadowShader; //Field offset: 0x28
	[ResourcePath("Shaders/2D/Shadow2D-Unshadow-Sprite.shader", 0)]
	[SerializeField]
	private Shader m_SpriteUnshadowShader; //Field offset: 0x30
	[ResourcePath("Shaders/2D/Shadow2D-Shadow-Geometry.shader", 0)]
	[SerializeField]
	private Shader m_GeometryShadowShader; //Field offset: 0x38
	[ResourcePath("Shaders/2D/Shadow2D-Unshadow-Geometry.shader", 0)]
	[SerializeField]
	private Shader m_GeometryUnshadowShader; //Field offset: 0x40
	[ResourcePath("Shaders/Utils/CopyDepth.shader", 0)]
	[SerializeField]
	private Shader m_CopyDepthPS; //Field offset: 0x48

	internal Shader copyDepthPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	internal Shader geometryShadowShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	internal Shader geometryUnshadowShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	internal Shader lightShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	internal Shader projectedShadowShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	internal Shader spriteShadowShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	internal Shader spriteUnshadowShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	public int version
	{
		 get { } //Length: 8
	}

	public Renderer2DResources() { }

	internal Shader get_copyDepthPS() { }

	internal Shader get_geometryShadowShader() { }

	internal Shader get_geometryUnshadowShader() { }

	internal Shader get_lightShader() { }

	internal Shader get_projectedShadowShader() { }

	internal Shader get_spriteShadowShader() { }

	internal Shader get_spriteUnshadowShader() { }

	public int get_version() { }

	internal void set_copyDepthPS(Shader value) { }

	internal void set_geometryShadowShader(Shader value) { }

	internal void set_geometryUnshadowShader(Shader value) { }

	internal void set_lightShader(Shader value) { }

	internal void set_projectedShadowShader(Shader value) { }

	internal void set_spriteShadowShader(Shader value) { }

	internal void set_spriteUnshadowShader(Shader value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

