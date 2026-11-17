namespace Photon.Realtime;

public class OnJoinRandomFailedMsg
{
	public short returnCode; //Field offset: 0x10
	public string message; //Field offset: 0x18

	internal OnJoinRandomFailedMsg(short returnCode, string message) { }

}

