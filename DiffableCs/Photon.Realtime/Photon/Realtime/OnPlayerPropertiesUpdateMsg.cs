namespace Photon.Realtime;

public class OnPlayerPropertiesUpdateMsg
{
	public Player targetPlayer; //Field offset: 0x10
	public PhotonHashtable changedProps; //Field offset: 0x18

	internal OnPlayerPropertiesUpdateMsg(Player targetPlayer, PhotonHashtable changedProps) { }

}

