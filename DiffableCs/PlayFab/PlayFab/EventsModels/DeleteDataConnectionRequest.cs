namespace PlayFab.EventsModels;

public class DeleteDataConnectionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Name; //Field offset: 0x20

	public DeleteDataConnectionRequest() { }

}

