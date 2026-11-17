namespace PlayFab.MultiplayerModels;

public class RequestPartyServiceRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public PartyNetworkConfiguration NetworkConfiguration; //Field offset: 0x20
	public string PartyId; //Field offset: 0x28
	public string PlayFabId; //Field offset: 0x30
	public List<string> PreferredRegions; //Field offset: 0x38

	public RequestPartyServiceRequest() { }

}

