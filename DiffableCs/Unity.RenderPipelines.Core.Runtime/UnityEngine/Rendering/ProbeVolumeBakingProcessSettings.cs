namespace UnityEngine.Rendering;

internal struct ProbeVolumeBakingProcessSettings
{
	public enum Mode : int
	{
		Global = null,
		Scene = null,
		Local = null,
	}

	[SerializeField]
	private SettingsVersion m_Version; //Field offset: 0x0
	public ProbeDilationSettings dilationSettings; //Field offset: 0x4
	public VirtualOffsetSettings virtualOffsetSettings; //Field offset: 0x18

	internal static ProbeVolumeBakingProcessSettings Default
	{
		 get { } //Length: 92
	}

	internal ProbeVolumeBakingProcessSettings(ProbeDilationSettings dilationSettings, VirtualOffsetSettings virtualOffsetSettings) { }

	internal static ProbeVolumeBakingProcessSettings get_Default() { }

	internal void SetDefaults() { }

	internal void Upgrade() { }

}

