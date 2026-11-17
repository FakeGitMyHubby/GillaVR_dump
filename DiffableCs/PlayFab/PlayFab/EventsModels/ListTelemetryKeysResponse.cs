namespace PlayFab.EventsModels;

public class ListTelemetryKeysResponse : PlayFabResultCommon
{
	public List<TelemetryKeyDetails> KeyDetails; //Field offset: 0x20

	public ListTelemetryKeysResponse() { }

}

