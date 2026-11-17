namespace Photon.Realtime;

public class OnRoomPropertiesUpdateMsg
{
	public PhotonHashtable changedProps; //Field offset: 0x10

	[Obsolete("Use changedProps.")]
	public PhotonHashtable propertiesThatChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal OnRoomPropertiesUpdateMsg(PhotonHashtable propertiesThatChanged) { }

	public PhotonHashtable get_propertiesThatChanged() { }

	public void set_propertiesThatChanged(PhotonHashtable value) { }

}

