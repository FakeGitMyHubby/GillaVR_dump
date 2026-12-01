namespace Photon.Realtime;

internal class InRoomCallbacksContainer : PlayFabRequestEvent<CreateBuildAliasRequest>
{
	private readonly RealtimeClient client; //Field offset: 0x28

	public InRoomCallbacksContainer(RealtimeClient client) { }

	public void OnMasterClientSwitched(Player newMasterClient) { }

	public void OnPlayerEnteredRoom(Player newPlayer) { }

	public void OnPlayerLeftRoom(Player otherPlayer) { }

	public void OnPlayerPropertiesUpdate(Player targetPlayer, PhotonHashtable changedProp) { }

	public void OnRoomPropertiesUpdate(PhotonHashtable propertiesThatChanged) { }

}

