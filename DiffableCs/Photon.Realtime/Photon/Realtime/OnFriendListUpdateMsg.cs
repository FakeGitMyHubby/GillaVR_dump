namespace Photon.Realtime;

public class OnFriendListUpdateMsg
{
	public List<FriendInfo> friendList; //Field offset: 0x10

	internal OnFriendListUpdateMsg(List<FriendInfo> friendList) { }

}

