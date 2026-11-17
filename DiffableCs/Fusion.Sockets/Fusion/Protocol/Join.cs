namespace Fusion.Protocol;

internal class Join : Message
{
	public JoinMessageType Type; //Field offset: 0x28
	public PluginGameMode GameMode; //Field offset: 0x29
	public PeerMode PeerMode; //Field offset: 0x2A
	public JoinRequests JoinRequests; //Field offset: 0x2C
	public byte[] UniqueId; //Field offset: 0x30
	public int PlayerRef; //Field offset: 0x38
	public byte[] EncryptionKey; //Field offset: 0x40
	public byte[] EncryptionKeySecret; //Field offset: 0x48
	public int PlayerCounterRef; //Field offset: 0x50

	public Join() { }

	public Join(JoinMessageType type, PluginGameMode mode, PeerMode peerMode, int playerRef = null, JoinRequests joinRequests = null, byte[] uniqueID = null, byte[] encryptionKey = null, byte[] encryptionKeySecret = null, int playerCounterRef = null, ProtocolMessageVersion protocolVersion = null, Version serializationVersion = null) { }

	protected override void SerializeProtected(BitStream stream) { }

	public override string ToString() { }

}

