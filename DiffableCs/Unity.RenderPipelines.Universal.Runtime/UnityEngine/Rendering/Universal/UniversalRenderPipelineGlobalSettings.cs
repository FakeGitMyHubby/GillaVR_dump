namespace UnityEngine.Rendering.Universal;

internal class UniversalRenderPipelineGlobalSettings
{
	public const string defaultAssetName = null; //Field offset: 0x0
	internal const int k_LastVersion = null; //Field offset: 0x0
	internal ShaderStrippingSetting m_ShaderStrippingSetting; //Field offset: 0x20
	internal URPShaderStrippingSetting m_URPShaderStrippingSetting; //Field offset: 0x28
	internal ShaderVariantLogLevel m_ShaderVariantLogLevel; //Field offset: 0x30
	internal bool m_ExportShaderVariants; //Field offset: 0x34
	internal bool m_StripDebugVariants; //Field offset: 0x35
	internal bool m_StripUnusedPostProcessingVariants; //Field offset: 0x36
	internal bool m_StripUnusedVariants; //Field offset: 0x37
	internal bool m_StripScreenCoordOverrideVariants; //Field offset: 0x38
	public bool supportRuntimeDebugDisplay; //Field offset: 0x39
	private RenderPipelineGraphicsSettingsContainer m_Settings; //Field offset: 0x40
	internal int m_AssetVersion; //Field offset: 0x48
	internal VolumeProfile m_ObsoleteDefaultVolumeProfile; //Field offset: 0x50
	internal string[] m_RenderingLayerNames; //Field offset: 0x58
	private uint m_ValidRenderingLayers; //Field offset: 0x60
	public string lightLayerName0; //Field offset: 0x68
	public string lightLayerName1; //Field offset: 0x70
	public string lightLayerName2; //Field offset: 0x78
	public string lightLayerName3; //Field offset: 0x80
	public string lightLayerName4; //Field offset: 0x88
	public string lightLayerName5; //Field offset: 0x90
	public string lightLayerName6; //Field offset: 0x98
	public string lightLayerName7; //Field offset: 0xA0
	internal ProbeVolumeSceneData apvScenesData; //Field offset: 0xA8

	public string[] lightLayerNames
	{
		 get { } //Length: 68
	}

	public string[] prefixedLightLayerNames
	{
		 get { } //Length: 68
	}

	protected override List<IRenderPipelineGraphicsSettings> settingsList
	{
		 get { } //Length: 24
	}

	public bool stripUnusedLODCrossFadeVariants
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public UniversalRenderPipelineGlobalSettings() { }

	public string[] get_lightLayerNames() { }

	public string[] get_prefixedLightLayerNames() { }

	protected override List<IRenderPipelineGraphicsSettings> get_settingsList() { }

	public bool get_stripUnusedLODCrossFadeVariants() { }

	internal ProbeVolumeSceneData GetOrCreateAPVSceneData() { }

	internal static VolumeProfile GetOrCreateDefaultVolumeProfile(VolumeProfile defaultVolumeProfile) { }

	internal bool IsAtLastVersion() { }

	public override void Reset() { }

	internal void ResetRenderingLayerNames() { }

	public void set_stripUnusedLODCrossFadeVariants(bool value) { }

}

