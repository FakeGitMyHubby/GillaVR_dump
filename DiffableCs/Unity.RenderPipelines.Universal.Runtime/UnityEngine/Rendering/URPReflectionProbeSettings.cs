namespace UnityEngine.Rendering;

[CategoryInfo(Name = "Lighting", Order = 21)]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class URPReflectionProbeSettings : AlignOfHelper<BatchDrawCommand>
{
	[HideInInspector]
	[SerializeField]
	private int version; //Field offset: 0x10
	[SerializeField]
	[Tooltip("Use ReflectionProbe rotation. Enabling this will improve the appearance of reflections when the ReflectionProbe isn't axis aligned, but may worsen performance on lower end platforms.")]
	private bool useReflectionProbeRotation; //Field offset: 0x14

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		 get { } //Length: 8
	}

	public bool UseReflectionProbeRotation
	{
		 get { } //Length: 8
	}

	public URPReflectionProbeSettings() { }

	public bool get_UseReflectionProbeRotation() { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

