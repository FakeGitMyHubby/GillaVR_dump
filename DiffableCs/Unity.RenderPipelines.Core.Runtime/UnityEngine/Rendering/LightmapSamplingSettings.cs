namespace UnityEngine.Rendering;

[CategoryInfo(Name = "Lighting", Order = 20)]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
public class LightmapSamplingSettings : T
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[SerializeField]
	[Tooltip("Use Bicubic Lightmap Sampling. Enabling this will improve the appearance of lightmaps, but may worsen performance on lower end platforms.")]
	private bool m_UseBicubicLightmapSampling; //Field offset: 0x14

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		 get { } //Length: 8
	}

	public bool useBicubicLightmapSampling
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public LightmapSamplingSettings() { }

	public bool get_useBicubicLightmapSampling() { }

	public void set_useBicubicLightmapSampling(bool value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

