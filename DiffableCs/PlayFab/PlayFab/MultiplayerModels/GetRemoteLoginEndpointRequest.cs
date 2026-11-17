namespace PlayFab.MultiplayerModels;

public class GetRemoteLoginEndpointRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string Region; //Field offset: 0x28
	public string VmId; //Field offset: 0x30

	public GetRemoteLoginEndpointRequest() { }

}

