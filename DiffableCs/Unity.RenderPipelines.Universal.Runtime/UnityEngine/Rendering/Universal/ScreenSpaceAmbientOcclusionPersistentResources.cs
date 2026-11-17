namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "R: SSAO Shader", Order = 1000)]
[ElementInfo(Order = 0)]
[HideInInspector]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
internal class ScreenSpaceAmbientOcclusionPersistentResources : T, AlignOfHelper<PassOutputData>
{
	[ResourcePath("Shaders/Utils/ScreenSpaceAmbientOcclusion.shader", 0)]
	[SerializeField]
	private Shader m_Shader; //Field offset: 0x10
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x18

	public bool isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	public Shader Shader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public int version
	{
		 get { } //Length: 8
	}

	public ScreenSpaceAmbientOcclusionPersistentResources() { }

	public bool get_isAvailableInPlayerBuild() { }

	public Shader get_Shader() { }

	public int get_version() { }

	public void set_Shader(Shader value) { }

}

