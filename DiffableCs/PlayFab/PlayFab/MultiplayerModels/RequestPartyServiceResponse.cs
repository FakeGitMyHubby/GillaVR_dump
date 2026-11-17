namespace PlayFab.MultiplayerModels;

public class RequestPartyServiceResponse : PlayFabResultCommon
{
	public string InvitationId; //Field offset: 0x20
	public string PartyId; //Field offset: 0x28
	public string Region; //Field offset: 0x30
	public string SerializedNetworkDescriptor; //Field offset: 0x38

	public RequestPartyServiceResponse() { }

}

