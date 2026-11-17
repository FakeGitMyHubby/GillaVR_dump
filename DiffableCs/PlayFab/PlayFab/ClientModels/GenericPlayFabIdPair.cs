namespace PlayFab.ClientModels;

public class GenericPlayFabIdPair : PlayFabBaseModel
{
	public GenericServiceId GenericId; //Field offset: 0x10
	public string PlayFabId; //Field offset: 0x18

	public GenericPlayFabIdPair() { }

}

