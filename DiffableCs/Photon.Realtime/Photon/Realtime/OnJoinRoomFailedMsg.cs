namespace Photon.Realtime;

public class OnJoinRoomFailedMsg
{
	public short returnCode; //Field offset: 0x10
	public string message; //Field offset: 0x18

	internal OnJoinRoomFailedMsg(short returnCode, string message) { }

}

