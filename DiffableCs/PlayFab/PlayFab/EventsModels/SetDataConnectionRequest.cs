namespace PlayFab.EventsModels;

public class SetDataConnectionRequest : PlayFabRequestCommon
{
	public DataConnectionSettings ConnectionSettings; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public bool IsActive; //Field offset: 0x28
	public string Name; //Field offset: 0x30
	public DataConnectionType Type; //Field offset: 0x38

	public SetDataConnectionRequest() { }

}

