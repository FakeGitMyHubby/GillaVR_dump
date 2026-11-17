namespace PlayFab.ClientModels;

public class GetTitlePublicKeyRequest : PlayFabRequestCommon
{
	public string TitleId; //Field offset: 0x18
	public string TitleSharedSecret; //Field offset: 0x20

	public GetTitlePublicKeyRequest() { }

}

