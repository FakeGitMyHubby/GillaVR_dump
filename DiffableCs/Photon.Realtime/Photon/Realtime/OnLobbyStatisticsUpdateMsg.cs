namespace Photon.Realtime;

public class OnLobbyStatisticsUpdateMsg
{
	public List<TypedLobbyInfo> lobbyStatistics; //Field offset: 0x10

	internal OnLobbyStatisticsUpdateMsg(List<TypedLobbyInfo> lobbyStatistics) { }

}

