namespace UnityEngine.Rendering.Universal;

public class PostProcessData : ScriptableObject
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	[CategoryInfo(Name = "R: Default PostProcess Shaders", Order = 1000)]
	[ElementInfo(Order = 0)]
	[HideInInspector]
	[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
	public sealed class ShaderResources : T, AlignOfHelper<BatchDrawCommandIndirect>
	{
		[ResourcePath("Shaders/PostProcessing/StopNaN.shader", 0)]
		public Shader stopNanPS; //Field offset: 0x10
		[ResourcePath("Shaders/PostProcessing/SubpixelMorphologicalAntialiasing.shader", 0)]
		public Shader subpixelMorphologicalAntialiasingPS; //Field offset: 0x18
		[ResourcePath("Shaders/PostProcessing/GaussianDepthOfField.shader", 0)]
		public Shader gaussianDepthOfFieldPS; //Field offset: 0x20
		[ResourcePath("Shaders/PostProcessing/BokehDepthOfField.shader", 0)]
		public Shader bokehDepthOfFieldPS; //Field offset: 0x28
		[ResourcePath("Shaders/PostProcessing/CameraMotionBlur.shader", 0)]
		public Shader cameraMotionBlurPS; //Field offset: 0x30
		[ResourcePath("Shaders/PostProcessing/PaniniProjection.shader", 0)]
		public Shader paniniProjectionPS; //Field offset: 0x38
		[ResourcePath("Shaders/PostProcessing/LutBuilderLdr.shader", 0)]
		public Shader lutBuilderLdrPS; //Field offset: 0x40
		[ResourcePath("Shaders/PostProcessing/LutBuilderHdr.shader", 0)]
		public Shader lutBuilderHdrPS; //Field offset: 0x48
		[ResourcePath("Shaders/PostProcessing/Bloom.shader", 0)]
		public Shader bloomPS; //Field offset: 0x50
		[ResourcePath("Shaders/PostProcessing/TemporalAA.shader", 0)]
		public Shader temporalAntialiasingPS; //Field offset: 0x58
		[ResourcePath("Shaders/PostProcessing/LensFlareDataDriven.shader", 0)]
		public Shader LensFlareDataDrivenPS; //Field offset: 0x60
		[ResourcePath("Shaders/PostProcessing/LensFlareScreenSpace.shader", 0)]
		public Shader LensFlareScreenSpacePS; //Field offset: 0x68
		[ResourcePath("Shaders/PostProcessing/ScalingSetup.shader", 0)]
		public Shader scalingSetupPS; //Field offset: 0x70
		[ResourcePath("Shaders/PostProcessing/EdgeAdaptiveSpatialUpsampling.shader", 0)]
		public Shader easuPS; //Field offset: 0x78
		[ResourcePath("Shaders/PostProcessing/UberPost.shader", 0)]
		public Shader uberPostPS; //Field offset: 0x80
		[ResourcePath("Shaders/PostProcessing/FinalPost.shader", 0)]
		public Shader finalPostPassPS; //Field offset: 0x88
		[HideInInspector]
		[SerializeField]
		private int m_ShaderResourcesVersion; //Field offset: 0x90

		public bool isAvailableInPlayerBuild
		{
			 get { } //Length: 8
		}

		public int version
		{
			 get { } //Length: 8
		}

		public ShaderResources() { }

		public bool get_isAvailableInPlayerBuild() { }

		public int get_version() { }

	}

	public ShaderResources shaders; //Field offset: 0x18
	public TextureResources textures; //Field offset: 0x20

	public PostProcessData() { }

}

