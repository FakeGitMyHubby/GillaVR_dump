namespace Fusion;

public sealed class HostMigrationToken
{
	private GameMode <GameMode>k__BackingField; //Field offset: 0x10
	private CloudCommunicator <CloudCommunicator>k__BackingField; //Field offset: 0x18
	private readonly Snapshot <HostSnapshot>k__BackingField; //Field offset: 0x20

	internal CloudCommunicator CloudCommunicator
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public GameMode GameMode
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private Snapshot HostSnapshot
	{
		 get { } //Length: 8
	}

	internal Nullable<NetworkId> ResumeId
	{
		 get { } //Length: 132
	}

	internal byte[] ResumeState
	{
		 get { } //Length: 24
	}

	internal Nullable<Tick> ResumeTick
	{
		 get { } //Length: 188
	}

	internal HostMigrationToken(Snapshot hostSnapshot, CloudCommunicator cloudCommunicator, GameMode gameMode) { }

	internal CloudCommunicator get_CloudCommunicator() { }

	public GameMode get_GameMode() { }

	private Snapshot get_HostSnapshot() { }

	internal Nullable<NetworkId> get_ResumeId() { }

	internal byte[] get_ResumeState() { }

	internal Nullable<Tick> get_ResumeTick() { }

	private void set_CloudCommunicator(CloudCommunicator value) { }

	private void set_GameMode(GameMode value) { }

}

