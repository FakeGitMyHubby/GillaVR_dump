namespace PlayFab.MultiplayerModels;

public class CustomTeamDifferenceRuleExpansion : PlayFabBaseModel
{
	public List<OverrideDouble> DifferenceOverrides; //Field offset: 0x10
	public uint SecondsBetweenExpansions; //Field offset: 0x18

	public CustomTeamDifferenceRuleExpansion() { }

}

