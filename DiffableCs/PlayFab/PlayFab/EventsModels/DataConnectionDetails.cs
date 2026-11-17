namespace PlayFab.EventsModels;

public class DataConnectionDetails : PlayFabBaseModel
{
	public DataConnectionSettings ConnectionSettings; //Field offset: 0x10
	public bool IsActive; //Field offset: 0x18
	public string Name; //Field offset: 0x20
	public DataConnectionStatusDetails Status; //Field offset: 0x28
	public DataConnectionType Type; //Field offset: 0x30

	public DataConnectionDetails() { }

}

