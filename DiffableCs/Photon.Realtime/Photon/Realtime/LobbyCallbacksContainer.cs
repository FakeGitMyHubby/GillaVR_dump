namespace Photon.Realtime;

internal class LobbyCallbacksContainer : IEnumerator<PlayerRef>
{
	private readonly RealtimeClient client; //Field offset: 0x28

	public LobbyCallbacksContainer(RealtimeClient client) { }

	public void OnJoinedLobby() { }

	public void OnLeftLobby() { }

	public void OnLobbyStatisticsUpdate(List<TypedLobbyInfo> lobbyStatistics) { }

	public void OnRoomListUpdate(List<RoomInfo> roomList) { }

}

