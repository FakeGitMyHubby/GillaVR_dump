namespace Fusion.Sockets;

internal class NetSocketRelay : IEnumerable<T[]>
{
	private long _handle; //Field offset: 0x10
	private readonly ICommunicator _communicator; //Field offset: 0x18

	public NetAddress LocalAddress
	{
		 get { } //Length: 308
	}

	public bool SupportsMultiThreading
	{
		 get { } //Length: 8
	}

	public NetSocketRelay(ICommunicator communicator) { }

	public NetAddress Bind(NetSocket socket, NetConfig config) { }

	public bool CanFragment(NetAddress address) { }

	public NetSocket Create(NetConfig config) { }

	public void DeleteEncryptionKey(NetAddress address) { }

	public void Destroy(NetSocket netSocket) { }

	public NetAddress get_LocalAddress() { }

	public bool get_SupportsMultiThreading() { }

	public void Initialize(NetConfig config) { }

	public bool Poll(NetSocket socket, long timeout) { }

	public int Receive(NetSocket socket, NetAddress* address, byte* buffer, int bufferLength) { }

	public int Send(NetSocket socket, NetAddress* address, byte* buffer, int bufferLength, bool reliable = null) { }

	public void SetupEncryption(byte[] key, byte[] encryptedKey) { }

}

