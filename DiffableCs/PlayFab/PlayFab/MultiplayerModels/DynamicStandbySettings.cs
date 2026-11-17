namespace PlayFab.MultiplayerModels;

public class DynamicStandbySettings : PlayFabBaseModel
{
	public List<DynamicStandbyThreshold> DynamicFloorMultiplierThresholds; //Field offset: 0x10
	public bool IsEnabled; //Field offset: 0x18
	public Nullable<int> RampDownSeconds; //Field offset: 0x1C

	public DynamicStandbySettings() { }

}

