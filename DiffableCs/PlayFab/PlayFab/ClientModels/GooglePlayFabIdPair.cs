namespace PlayFab.ClientModels;

public class GooglePlayFabIdPair : PlayFabBaseModel
{
	public string GoogleId; //Field offset: 0x10
	public string PlayFabId; //Field offset: 0x18

	public GooglePlayFabIdPair() { }

}

