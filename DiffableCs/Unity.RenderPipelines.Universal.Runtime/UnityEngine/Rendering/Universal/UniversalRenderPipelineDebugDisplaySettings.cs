namespace UnityEngine.Rendering.Universal;

public class UniversalRenderPipelineDebugDisplaySettings
{
	private DebugDisplaySettingsCommon <commonSettings>k__BackingField; //Field offset: 0x18
	private DebugDisplaySettingsMaterial <materialSettings>k__BackingField; //Field offset: 0x20
	private DebugDisplaySettingsRendering <renderingSettings>k__BackingField; //Field offset: 0x28
	private DebugDisplaySettingsLighting <lightingSettings>k__BackingField; //Field offset: 0x30
	private DebugDisplaySettingsVolume <volumeSettings>k__BackingField; //Field offset: 0x38
	private DebugDisplaySettingsStats<URPProfileId> <displayStats>k__BackingField; //Field offset: 0x40
	private DebugDisplayGPUResidentDrawer <gpuResidentDrawerSettings>k__BackingField; //Field offset: 0x48

	private DebugDisplaySettingsCommon commonSettings
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal DebugDisplaySettingsStats<URPProfileId> displayStats
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal DebugDisplayGPUResidentDrawer gpuResidentDrawerSettings
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public override bool IsPostProcessingAllowed
	{
		 get { } //Length: 676
	}

	public DebugDisplaySettingsLighting lightingSettings
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public DebugDisplaySettingsMaterial materialSettings
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public DebugDisplaySettingsRendering renderingSettings
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public DebugDisplaySettingsVolume volumeSettings
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public UniversalRenderPipelineDebugDisplaySettings() { }

	private DebugDisplaySettingsCommon get_commonSettings() { }

	internal DebugDisplaySettingsStats<URPProfileId> get_displayStats() { }

	internal DebugDisplayGPUResidentDrawer get_gpuResidentDrawerSettings() { }

	public override bool get_IsPostProcessingAllowed() { }

	public DebugDisplaySettingsLighting get_lightingSettings() { }

	public DebugDisplaySettingsMaterial get_materialSettings() { }

	public DebugDisplaySettingsRendering get_renderingSettings() { }

	public DebugDisplaySettingsVolume get_volumeSettings() { }

	public override void Reset() { }

	private void set_commonSettings(DebugDisplaySettingsCommon value) { }

	private void set_displayStats(DebugDisplaySettingsStats<URPProfileId> value) { }

	private void set_gpuResidentDrawerSettings(DebugDisplayGPUResidentDrawer value) { }

	private void set_lightingSettings(DebugDisplaySettingsLighting value) { }

	private void set_materialSettings(DebugDisplaySettingsMaterial value) { }

	private void set_renderingSettings(DebugDisplaySettingsRendering value) { }

	private void set_volumeSettings(DebugDisplaySettingsVolume value) { }

	internal void UpdateDisplayStats() { }

	internal void UpdateMaterials() { }

}

