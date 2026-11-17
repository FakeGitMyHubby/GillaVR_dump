namespace PlayFab.AddonModels;

public class GetPSNResponse : PlayFabResultCommon
{
	public string ClientID; //Field offset: 0x20
	public bool Created; //Field offset: 0x28
	public string NextGenClientID; //Field offset: 0x30

	public GetPSNResponse() { }

}

