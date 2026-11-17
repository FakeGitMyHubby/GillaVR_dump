namespace PlayFab.ClientModels;

public class PSNOnlinePlayFabIdPair : PlayFabBaseModel
{
	public string PlayFabId; //Field offset: 0x10
	public string PSNOnlineId; //Field offset: 0x18

	public PSNOnlinePlayFabIdPair() { }

}

