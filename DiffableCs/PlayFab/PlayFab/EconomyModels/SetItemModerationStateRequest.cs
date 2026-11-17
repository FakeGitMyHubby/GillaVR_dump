namespace PlayFab.EconomyModels;

public class SetItemModerationStateRequest : PlayFabRequestCommon
{
	public CatalogAlternateId AlternateId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string Id; //Field offset: 0x28
	public string Reason; //Field offset: 0x30
	public Nullable<ModerationStatus> Status; //Field offset: 0x38

	public SetItemModerationStateRequest() { }

}

