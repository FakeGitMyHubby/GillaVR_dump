namespace Fusion.Protocol;

internal class HostMigration : Message
{
	public PeerMode PeerMode; //Field offset: 0x28

	public HostMigration() { }

	public HostMigration(PeerMode peerMode, ProtocolMessageVersion protocolVersion = null, Version serializationVersion = null) { }

	protected override void SerializeProtected(BitStream stream) { }

	public override string ToString() { }

}

