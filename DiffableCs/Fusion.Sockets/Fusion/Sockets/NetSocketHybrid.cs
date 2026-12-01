namespace Fusion.Sockets;

internal class NetSocketHybrid : NativeArray<XrSpatialCapabilityFeatureEXT>
{
	private NetSocket _relayNetSocketRef; //Field offset: 0x10
	private NetAddress _relayAddress; //Field offset: 0x18
	private readonly NetSocketRelay _relaySocket; //Field offset: 0x30
	private readonly NetSocketNative _nativeSocket; //Field offset: 0x38
	private readonly ICommunicator _client; //Field offset: 0x40

	public bool SupportsMultiThreading
	{
		 get { } //Length: 8
	}

	public NetSocketHybrid(ICommunicator client) { }

	public NetAddress Bind(NetSocket socket, NetConfig config) { }

	public bool CanFragment(NetAddress address) { }

	public NetSocket Create(NetConfig config) { }

	public void DeleteEncryptionKey(NetAddress address) { }

	public void Destroy(NetSocket netSocket) { }

	public bool get_SupportsMultiThreading() { }

	public void Initialize(NetConfig config) { }

	public bool Poll(NetSocket socket, long timeout) { }

	public int Receive(NetSocket socket, NetAddress* address, byte* buffer, int bufferLength) { }

	public int Send(NetSocket socket, NetAddress* address, byte* buffer, int bufferLength, bool reliable = null) { }

	public void SetupEncryption(byte[] key, byte[] encryptedKey) { }

}

