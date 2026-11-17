namespace PlayFab.MultiplayerModels;

public class ListQosServersForTitleRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<bool> IncludeAllRegions; //Field offset: 0x20
	public string RoutingPreference; //Field offset: 0x28

	public ListQosServersForTitleRequest() { }

}

