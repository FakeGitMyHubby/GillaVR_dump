namespace PlayFab.EventsModels;

public class SetDataConnectionActiveResponse : PlayFabResultCommon
{
	public DataConnectionDetails DataConnection; //Field offset: 0x20
	public bool WasUpdated; //Field offset: 0x28

	public SetDataConnectionActiveResponse() { }

}

