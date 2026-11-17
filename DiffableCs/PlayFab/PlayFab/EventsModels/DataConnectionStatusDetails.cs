namespace PlayFab.EventsModels;

public class DataConnectionStatusDetails : PlayFabBaseModel
{
	public string Error; //Field offset: 0x10
	public string ErrorMessage; //Field offset: 0x18
	public Nullable<DateTime> MostRecentErrorTime; //Field offset: 0x20
	public Nullable<DataConnectionErrorState> State; //Field offset: 0x30

	public DataConnectionStatusDetails() { }

}

