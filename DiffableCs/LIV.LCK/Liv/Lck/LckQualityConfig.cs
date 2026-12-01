namespace Liv.Lck;

public class LckQualityConfig : ScriptableObject, T
{
	public List<QualityOption> BaseAndroidQualityOptions; //Field offset: 0x18
	public List<QualityOptionOverride> AndroidOptionsDeviceOverrides; //Field offset: 0x20
	public List<QualityOption> DesktopQualityOptions; //Field offset: 0x28

	public LckQualityConfig() { }

	private Nullable<DeviceModel> GetCurrentDeviceModel() { }

	public List<QualityOption> GetQualityOptionsForSystem() { }

}

