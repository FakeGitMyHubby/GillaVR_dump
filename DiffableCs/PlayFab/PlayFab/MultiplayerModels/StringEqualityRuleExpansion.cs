namespace PlayFab.MultiplayerModels;

public class StringEqualityRuleExpansion : PlayFabBaseModel
{
	public List<bool> EnabledOverrides; //Field offset: 0x10
	public uint SecondsBetweenExpansions; //Field offset: 0x18

	public StringEqualityRuleExpansion() { }

}

