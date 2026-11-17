namespace Photon.Realtime;

public class OnCreateRoomFailedMsg
{
	public short returnCode; //Field offset: 0x10
	public string message; //Field offset: 0x18

	internal OnCreateRoomFailedMsg(short returnCode, string message) { }

}

