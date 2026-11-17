namespace Photon.Realtime;

public class MatchMakingCallbacksContainer : IEnumerator<PlayerRef>
{
	private readonly RealtimeClient client; //Field offset: 0x28

	public MatchMakingCallbacksContainer(RealtimeClient client) { }

	public void OnCreatedRoom() { }

	public void OnCreateRoomFailed(short returnCode, string message) { }

	public void OnFriendListUpdate(List<FriendInfo> friendList) { }

	public void OnJoinedRoom() { }

	public void OnJoinRandomFailed(short returnCode, string message) { }

	public void OnJoinRoomFailed(short returnCode, string message) { }

	public void OnLeftRoom() { }

}

