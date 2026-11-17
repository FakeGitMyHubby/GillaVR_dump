namespace PlayFab.MultiplayerModels;

public class CustomRegionSelectionRuleExpansion : PlayFabBaseModel
{
	public List<OverrideUnsignedInt> MaxLatencyOverrides; //Field offset: 0x10
	public uint SecondsBetweenExpansions; //Field offset: 0x18

	public CustomRegionSelectionRuleExpansion() { }

}

