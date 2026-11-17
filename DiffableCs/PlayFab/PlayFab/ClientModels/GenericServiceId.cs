namespace PlayFab.ClientModels;

public class GenericServiceId : PlayFabBaseModel
{
	public string ServiceName; //Field offset: 0x10
	public string UserId; //Field offset: 0x18

	public GenericServiceId() { }

}

