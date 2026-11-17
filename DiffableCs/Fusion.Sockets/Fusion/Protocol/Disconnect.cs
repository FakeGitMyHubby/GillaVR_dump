namespace Fusion.Protocol;

internal class Disconnect : Message
{
	public DisconnectReason DisconnectReason; //Field offset: 0x28

	public Disconnect() { }

	public Disconnect(DisconnectReason reason, ProtocolMessageVersion protocolVersion = null, Version serializationVersion = null) { }

	protected override void SerializeProtected(BitStream stream) { }

	public override string ToString() { }

}

