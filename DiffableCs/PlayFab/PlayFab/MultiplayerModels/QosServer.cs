namespace PlayFab.MultiplayerModels;

public class QosServer : PlayFabBaseModel
{
	public string Region; //Field offset: 0x10
	public string ServerUrl; //Field offset: 0x18

	public QosServer() { }

}

