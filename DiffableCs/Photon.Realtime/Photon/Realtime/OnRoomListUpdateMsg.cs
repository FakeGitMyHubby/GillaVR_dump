namespace Photon.Realtime;

public class OnRoomListUpdateMsg
{
	public List<RoomInfo> roomList; //Field offset: 0x10

	internal OnRoomListUpdateMsg(List<RoomInfo> roomList) { }

}

