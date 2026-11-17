namespace UnityEngine.Rendering.Universal;

[ExcludeFromPreset]
[MovedFrom(True, "UnityEngine.Experimental.Rendering.Universal", null, null)]
[Tooltip("Render Objects simplifies the injection of additional render passes by exposing a selection of commonly used settings.")]
public class RenderObjects : ScriptableRendererFeature
{
	public class FilterSettings
	{
		public RenderQueueType RenderQueueType; //Field offset: 0x10
		public LayerMask LayerMask; //Field offset: 0x14
		public string[] PassNames; //Field offset: 0x18

		public FilterSettings() { }

	}

	public enum OverrideMaterialMode : int
	{
		None = null,
		Material = null,
		Shader = null,
	}

	public class RenderObjectsSettings
	{
		private enum Version : int
		{
			Uninitialised = null,
			Initial = null,
			AddFetchColorBufferCheckbox = null,
			Count = null,
			Latest = null,
		}

		public string passTag; //Field offset: 0x10
		public RenderPassEvent Event; //Field offset: 0x18
		public FilterSettings filterSettings; //Field offset: 0x20
		public Material overrideMaterial; //Field offset: 0x28
		public int overrideMaterialPassIndex; //Field offset: 0x30
		public Shader overrideShader; //Field offset: 0x38
		public int overrideShaderPassIndex; //Field offset: 0x40
		public OverrideMaterialMode overrideMode; //Field offset: 0x44
		public bool overrideDepthState; //Field offset: 0x48
		public CompareFunction depthCompareFunction; //Field offset: 0x4C
		public bool enableWrite; //Field offset: 0x50
		public StencilStateData stencilSettings; //Field offset: 0x58
		public CustomCameraSettings cameraSettings; //Field offset: 0x60

		public RenderObjectsSettings() { }

	}

	public RenderObjectsSettings settings; //Field offset: 0x28
	private RenderObjectsPass renderObjectsPass; //Field offset: 0x30

	public RenderObjects() { }

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public override void Create() { }

}

