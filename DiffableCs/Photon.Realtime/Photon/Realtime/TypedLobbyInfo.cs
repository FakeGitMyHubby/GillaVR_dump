namespace Photon.Realtime;

public class TypedLobbyInfo : TypedLobby
{
	private int <PlayerCount>k__BackingField; //Field offset: 0x1C
	private int <RoomCount>k__BackingField; //Field offset: 0x20

	public int PlayerCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int RoomCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal TypedLobbyInfo(string name, LobbyType type, int playerCount, int roomCount) { }

	public int get_PlayerCount() { }

	public int get_RoomCount() { }

	private void set_PlayerCount(int value) { }

	private void set_RoomCount(int value) { }

	public override string ToString() { }

}

