namespace PlayFab.MultiplayerModels;

public class CreateTitleMultiplayerServersQuotaChangeRequest : PlayFabRequestCommon
{
	public string ChangeDescription; //Field offset: 0x18
	public List<CoreCapacityChange> Changes; //Field offset: 0x20
	public string ContactEmail; //Field offset: 0x28
	public Dictionary<string, string> CustomTags; //Field offset: 0x30
	public string Notes; //Field offset: 0x38
	public Nullable<DateTime> StartDate; //Field offset: 0x40

	public CreateTitleMultiplayerServersQuotaChangeRequest() { }

}

