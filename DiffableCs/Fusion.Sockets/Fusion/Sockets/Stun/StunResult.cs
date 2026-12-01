namespace Fusion.Sockets.Stun;

internal class StunResult
{
	public static readonly StunResult Invalid; //Field offset: 0x0
	public NATType NatType; //Field offset: 0x10
	private NetAddress <PublicEndPoint>k__BackingField; //Field offset: 0x18
	private NetAddress <PrivateEndPoint>k__BackingField; //Field offset: 0x30

	public bool IsValid
	{
		 get { } //Length: 216
	}

	public NetAddress PrivateEndPoint
	{
		 get { } //Length: 20
		private set { } //Length: 20
	}

	public NetAddress PublicEndPoint
	{
		 get { } //Length: 20
		private set { } //Length: 20
	}

	private static StunResult() { }

	private StunResult(NetAddress publicEndPoint = null, NetAddress privateEndPoint = null) { }

	public static StunResult BuildStunResult(NetAddress publicEndPoint1, NetAddress publicEndPoint2, NetAddress privateEndPoint) { }

	public bool get_IsValid() { }

	public NetAddress get_PrivateEndPoint() { }

	public NetAddress get_PublicEndPoint() { }

	private void set_PrivateEndPoint(NetAddress value) { }

	private void set_PublicEndPoint(NetAddress value) { }

	public override string ToString() { }

}

