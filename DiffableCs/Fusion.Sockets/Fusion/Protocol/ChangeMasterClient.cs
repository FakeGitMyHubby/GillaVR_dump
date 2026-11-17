namespace Fusion.Protocol;

internal class ChangeMasterClient : Message
{
	public int NewMasterClientCandidate; //Field offset: 0x28

	public ChangeMasterClient() { }

	public ChangeMasterClient(int newMasterClientCandidate, ProtocolMessageVersion protocolVersion = null, Version serializationVersion = null) { }

	protected override void SerializeProtected(BitStream stream) { }

	public override string ToString() { }

}

