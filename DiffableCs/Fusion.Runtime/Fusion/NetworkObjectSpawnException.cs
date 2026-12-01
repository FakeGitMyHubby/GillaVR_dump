namespace Fusion;

public sealed class NetworkObjectSpawnException : Exception
{
	private readonly Nullable<NetworkObjectTypeId> <TypeId>k__BackingField; //Field offset: 0x8C
	private readonly NetworkSpawnStatus <Status>k__BackingField; //Field offset: 0x98

	public override string Message
	{
		 get { } //Length: 304
	}

	public NetworkSpawnStatus Status
	{
		 get { } //Length: 8
	}

	public Nullable<NetworkObjectTypeId> TypeId
	{
		 get { } //Length: 16
	}

	public NetworkObjectSpawnException(NetworkSpawnStatus status, Nullable<NetworkObjectTypeId> id = null) { }

	public override string get_Message() { }

	public NetworkSpawnStatus get_Status() { }

	public Nullable<NetworkObjectTypeId> get_TypeId() { }

}

