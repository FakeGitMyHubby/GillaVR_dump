namespace Fusion.Protocol;

internal class ReflexiveInfo : Message
{
	public int ActorNr; //Field offset: 0x28
	public NetAddress PublicAddr; //Field offset: 0x30
	public NetAddress PrivateAddr; //Field offset: 0x48
	public NATType NatType; //Field offset: 0x60
	public byte[] UniqueId; //Field offset: 0x68

	public override bool IsValid
	{
		 get { } //Length: 140
	}

	public ReflexiveInfo() { }

	public ReflexiveInfo(int actorNr, NetAddress publicAddr, NetAddress privateAddr, NATType stunNatType, byte[] uniqueID = null, ProtocolMessageVersion protocolVersion = null, Version serializationVersion = null) { }

	public override bool get_IsValid() { }

	protected override void SerializeProtected(BitStream stream) { }

	public override string ToString() { }

}

