namespace Fusion;

public struct NetworkPhysicsData : IPropertyBag<HashSet<TKey>>
{
	public const int WORDS = null; //Field offset: 0x0
	public Vector3Compressed LinearVelocity; //Field offset: 0x0
	public Vector3Compressed AngularVelocity; //Field offset: 0xC
	public int _flagsEncoded; //Field offset: 0x18

	public int Constraints
	{
		 get { } //Length: 8
	}

	public NetworkRigidbodyFlags Flags
	{
		 get { } //Length: 8
	}

	public ValueTuple<NetworkRigidbodyFlags, int> FlagsAndConstraints
	{
		 get { } //Length: 100
		 set { } //Length: 16
	}

	public int get_Constraints() { }

	public NetworkRigidbodyFlags get_Flags() { }

	public ValueTuple<NetworkRigidbodyFlags, int> get_FlagsAndConstraints() { }

	public void set_FlagsAndConstraints(ValueTuple<NetworkRigidbodyFlags, int> value) { }

}

