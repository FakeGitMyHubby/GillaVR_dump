namespace PlayFab.MultiplayerModels;

public class PartyNetworkConfiguration : PlayFabBaseModel
{
	public string DirectPeerConnectivityOptions; //Field offset: 0x10
	public uint MaxDevices; //Field offset: 0x18
	public uint MaxDevicesPerUser; //Field offset: 0x1C
	public uint MaxEndpointsPerDevice; //Field offset: 0x20
	public uint MaxUsers; //Field offset: 0x24
	public uint MaxUsersPerDevice; //Field offset: 0x28
	public PartyInvitationConfiguration PartyInvitationConfiguration; //Field offset: 0x30

	public PartyNetworkConfiguration() { }

}

