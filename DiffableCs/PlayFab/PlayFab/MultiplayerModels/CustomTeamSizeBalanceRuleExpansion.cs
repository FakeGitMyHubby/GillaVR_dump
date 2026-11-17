namespace PlayFab.MultiplayerModels;

public class CustomTeamSizeBalanceRuleExpansion : PlayFabBaseModel
{
	public List<OverrideUnsignedInt> DifferenceOverrides; //Field offset: 0x10
	public uint SecondsBetweenExpansions; //Field offset: 0x18

	public CustomTeamSizeBalanceRuleExpansion() { }

}

