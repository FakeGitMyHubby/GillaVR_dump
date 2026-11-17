namespace Fusion.Protocol;

internal class NetworkConfigSync : Message
{
	public SyncType Type; //Field offset: 0x28
	public string NetworkConfig; //Field offset: 0x30

	public NetworkConfigSync() { }

	public NetworkConfigSync(SyncType type, string serializedNetworkConfig, ProtocolMessageVersion protocolVersion = null, Version serializationVersion = null) { }

	protected override void SerializeProtected(BitStream stream) { }

	public override string ToString() { }

}

