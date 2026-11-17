namespace PlayFab.EventsModels;

public class SetDataConnectionActiveRequest : PlayFabRequestCommon
{
	public bool Active; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string Name; //Field offset: 0x28

	public SetDataConnectionActiveRequest() { }

}

