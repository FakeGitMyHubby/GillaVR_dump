namespace UnityEngine.Rendering.Universal;

public class UniversalRenderPipelineDebugDisplaySettings
{
	[CompilerGenerated]
	private DebugDisplaySettingsCommon <commonSettings>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private DebugDisplaySettingsMaterial <materialSettings>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private DebugDisplaySettingsRendering <renderingSettings>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private DebugDisplaySettingsLighting <lightingSettings>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private DebugDisplaySettingsVolume <volumeSettings>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private DebugDisplaySettingsStats<URPProfileId> <displayStats>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private DebugDisplayGPUResidentDrawer <gpuResidentDrawerSettings>k__BackingField; //Field offset: 0x48

	private DebugDisplaySettingsCommon commonSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal DebugDisplaySettingsStats<URPProfileId> displayStats
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal DebugDisplayGPUResidentDrawer gpuResidentDrawerSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override bool IsPostProcessingAllowed
	{
		 get { } //Length: 676
	}

	public DebugDisplaySettingsLighting lightingSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DebugDisplaySettingsMaterial materialSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DebugDisplaySettingsRendering renderingSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DebugDisplaySettingsVolume volumeSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public UniversalRenderPipelineDebugDisplaySettings() { }

	[CompilerGenerated]
	private DebugDisplaySettingsCommon get_commonSettings() { }

	[CompilerGenerated]
	internal DebugDisplaySettingsStats<URPProfileId> get_displayStats() { }

	[CompilerGenerated]
	internal DebugDisplayGPUResidentDrawer get_gpuResidentDrawerSettings() { }

	public override bool get_IsPostProcessingAllowed() { }

	[CompilerGenerated]
	public DebugDisplaySettingsLighting get_lightingSettings() { }

	[CompilerGenerated]
	public DebugDisplaySettingsMaterial get_materialSettings() { }

	[CompilerGenerated]
	public DebugDisplaySettingsRendering get_renderingSettings() { }

	[CompilerGenerated]
	public DebugDisplaySettingsVolume get_volumeSettings() { }

	public override void Reset() { }

	[CompilerGenerated]
	private void set_commonSettings(DebugDisplaySettingsCommon value) { }

	[CompilerGenerated]
	private void set_displayStats(DebugDisplaySettingsStats<URPProfileId> value) { }

	[CompilerGenerated]
	private void set_gpuResidentDrawerSettings(DebugDisplayGPUResidentDrawer value) { }

	[CompilerGenerated]
	private void set_lightingSettings(DebugDisplaySettingsLighting value) { }

	[CompilerGenerated]
	private void set_materialSettings(DebugDisplaySettingsMaterial value) { }

	[CompilerGenerated]
	private void set_renderingSettings(DebugDisplaySettingsRendering value) { }

	[CompilerGenerated]
	private void set_volumeSettings(DebugDisplaySettingsVolume value) { }

	internal void UpdateDisplayStats() { }

	internal void UpdateMaterials() { }

}

