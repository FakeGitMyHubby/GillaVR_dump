namespace Photon.Voice.Unity.UtilityScripts;

public class ConnectAndJoin : MonoBehaviour, T, PlayFabRequestEvent<GrantCharacterToUserRequest>
{
	private VoiceConnection voiceConnection; //Field offset: 0x20
	public bool RandomRoom; //Field offset: 0x28
	private bool autoConnect; //Field offset: 0x29
	private bool publishUserId; //Field offset: 0x2A
	public string RoomName; //Field offset: 0x30
	private readonly EnterRoomArgs enterRoomParams; //Field offset: 0x38

	public bool IsConnected
	{
		 get { } //Length: 144
	}

	public ConnectAndJoin() { }

	public void ConnectNow() { }

	public bool get_IsConnected() { }

	public void OnConnected() { }

	public void OnConnectedToMaster() { }

	public void OnCreatedRoom() { }

	public void OnCreateRoomFailed(short returnCode, string message) { }

	public void OnCustomAuthenticationFailed(string debugMessage) { }

	public void OnCustomAuthenticationResponse(Dictionary<string, object> data) { }

	private void OnDestroy() { }

	public void OnDisconnected(DisconnectCause cause) { }

	public void OnFriendListUpdate(List<FriendInfo> friendList) { }

	public void OnJoinedRoom() { }

	public void OnJoinRandomFailed(short returnCode, string message) { }

	public void OnJoinRoomFailed(short returnCode, string message) { }

	public void OnLeftRoom() { }

	public void OnRegionListReceived(RegionHandler regionHandler) { }

	private void Start() { }

}

