namespace PlayFab.EventsModels;

public class TelemetryKeyDetails : PlayFabBaseModel
{
	public DateTime CreateTime; //Field offset: 0x10
	public bool IsActive; //Field offset: 0x18
	public string KeyValue; //Field offset: 0x20
	public DateTime LastUpdateTime; //Field offset: 0x28
	public string Name; //Field offset: 0x30

	public TelemetryKeyDetails() { }

}

