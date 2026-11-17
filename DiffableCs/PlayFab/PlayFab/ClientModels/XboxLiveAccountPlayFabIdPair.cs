namespace PlayFab.ClientModels;

public class XboxLiveAccountPlayFabIdPair : PlayFabBaseModel
{
	public string PlayFabId; //Field offset: 0x10
	public string XboxLiveAccountId; //Field offset: 0x18

	public XboxLiveAccountPlayFabIdPair() { }

}

