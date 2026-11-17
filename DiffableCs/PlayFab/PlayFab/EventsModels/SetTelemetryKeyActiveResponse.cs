namespace PlayFab.EventsModels;

public class SetTelemetryKeyActiveResponse : PlayFabResultCommon
{
	public TelemetryKeyDetails KeyDetails; //Field offset: 0x20
	public bool WasKeyUpdated; //Field offset: 0x28

	public SetTelemetryKeyActiveResponse() { }

}

