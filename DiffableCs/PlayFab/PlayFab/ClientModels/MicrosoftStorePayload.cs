namespace PlayFab.ClientModels;

public class MicrosoftStorePayload : PlayFabBaseModel
{
	public string CollectionsMsIdKey; //Field offset: 0x10
	public string UserId; //Field offset: 0x18
	public string XboxToken; //Field offset: 0x20

	public MicrosoftStorePayload() { }

}

