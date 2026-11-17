namespace PlayFab.MultiplayerModels;

public class CustomDifferenceRuleExpansion : PlayFabBaseModel
{
	public List<OverrideDouble> DifferenceOverrides; //Field offset: 0x10
	public uint SecondsBetweenExpansions; //Field offset: 0x18

	public CustomDifferenceRuleExpansion() { }

}

