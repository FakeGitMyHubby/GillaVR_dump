namespace PlayFab.ClientModels;

public class PlayStation5Payload : PlayFabBaseModel
{
	public List<string> Ids; //Field offset: 0x10
	public string ServiceLabel; //Field offset: 0x18

	public PlayStation5Payload() { }

}

