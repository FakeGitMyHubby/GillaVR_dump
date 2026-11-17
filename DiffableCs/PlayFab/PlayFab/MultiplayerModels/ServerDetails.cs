namespace PlayFab.MultiplayerModels;

public class ServerDetails : PlayFabBaseModel
{
	public string Fqdn; //Field offset: 0x10
	public string IPV4Address; //Field offset: 0x18
	public List<Port> Ports; //Field offset: 0x20
	public string Region; //Field offset: 0x28
	public string ServerId; //Field offset: 0x30

	public ServerDetails() { }

}

