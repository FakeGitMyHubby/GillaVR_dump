namespace Photon.Realtime;

public class TypedLobbyInfo : TypedLobby
{
	[CompilerGenerated]
	private int <PlayerCount>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <RoomCount>k__BackingField; //Field offset: 0x20

	public int PlayerCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int RoomCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal TypedLobbyInfo(string name, LobbyType type, int playerCount, int roomCount) { }

	[CompilerGenerated]
	public int get_PlayerCount() { }

	[CompilerGenerated]
	public int get_RoomCount() { }

	[CompilerGenerated]
	private void set_PlayerCount(int value) { }

	[CompilerGenerated]
	private void set_RoomCount(int value) { }

	public override string ToString() { }

}

