namespace Fusion;

public sealed class HostMigrationToken
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private GameMode <GameMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private CloudCommunicator <CloudCommunicator>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly Snapshot <HostSnapshot>k__BackingField; //Field offset: 0x20

	internal CloudCommunicator CloudCommunicator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public GameMode GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private Snapshot HostSnapshot
	{
		[CompilerGenerated]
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

	[CompilerGenerated]
	internal CloudCommunicator get_CloudCommunicator() { }

	[CompilerGenerated]
	public GameMode get_GameMode() { }

	[CompilerGenerated]
	private Snapshot get_HostSnapshot() { }

	internal Nullable<NetworkId> get_ResumeId() { }

	internal byte[] get_ResumeState() { }

	internal Nullable<Tick> get_ResumeTick() { }

	[CompilerGenerated]
	private void set_CloudCommunicator(CloudCommunicator value) { }

	[CompilerGenerated]
	private void set_GameMode(GameMode value) { }

}

