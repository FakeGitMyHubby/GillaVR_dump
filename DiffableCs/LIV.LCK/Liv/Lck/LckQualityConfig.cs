namespace Liv.Lck;

[CreateAssetMenu(fileName = "LckQualityConfig", menuName = "LIV/LCK/QualityConfig")]
public class LckQualityConfig : ScriptableObject, IComparable<NetworkObjectGuid>
{
	[Header("Android")]
	public List<QualityOption> BaseAndroidQualityOptions; //Field offset: 0x18
	public List<QualityOptionOverride> AndroidOptionsDeviceOverrides; //Field offset: 0x20
	[Header("Desktop")]
	public List<QualityOption> DesktopQualityOptions; //Field offset: 0x28

	public LckQualityConfig() { }

	private Nullable<DeviceModel> GetCurrentDeviceModel() { }

	public List<QualityOption> GetQualityOptionsForSystem() { }

}

