namespace Fusion;

[NetworkStructWeaved(7)]
public struct NetworkPhysicsData : T
{
	public const int WORDS = null; //Field offset: 0x0
	public Vector3Compressed LinearVelocity; //Field offset: 0x0
	public Vector3Compressed AngularVelocity; //Field offset: 0xC
	public int _flagsEncoded; //Field offset: 0x18

	public int Constraints
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public NetworkRigidbodyFlags Flags
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"flags", "constraints"})]
	public ValueTuple<NetworkRigidbodyFlags, int> FlagsAndConstraints
	{
		[IsReadOnly]
		 get { } //Length: 100
		 set { } //Length: 16
	}

	[IsReadOnly]
	public int get_Constraints() { }

	[IsReadOnly]
	public NetworkRigidbodyFlags get_Flags() { }

	[IsReadOnly]
	public ValueTuple<NetworkRigidbodyFlags, int> get_FlagsAndConstraints() { }

	public void set_FlagsAndConstraints(ValueTuple<NetworkRigidbodyFlags, int> value) { }

}

