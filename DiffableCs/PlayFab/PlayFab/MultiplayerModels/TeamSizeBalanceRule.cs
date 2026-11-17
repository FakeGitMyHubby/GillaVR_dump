namespace PlayFab.MultiplayerModels;

public class TeamSizeBalanceRule : PlayFabBaseModel
{
	public CustomTeamSizeBalanceRuleExpansion CustomExpansion; //Field offset: 0x10
	public uint Difference; //Field offset: 0x18
	public LinearTeamSizeBalanceRuleExpansion LinearExpansion; //Field offset: 0x20
	public string Name; //Field offset: 0x28
	public Nullable<uint> SecondsUntilOptional; //Field offset: 0x30

	public TeamSizeBalanceRule() { }

}

