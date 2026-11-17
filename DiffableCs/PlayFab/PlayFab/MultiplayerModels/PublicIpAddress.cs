namespace PlayFab.MultiplayerModels;

public class PublicIpAddress : PlayFabBaseModel
{
	public string FQDN; //Field offset: 0x10
	public string IpAddress; //Field offset: 0x18
	public string RoutingType; //Field offset: 0x20

	public PublicIpAddress() { }

}

