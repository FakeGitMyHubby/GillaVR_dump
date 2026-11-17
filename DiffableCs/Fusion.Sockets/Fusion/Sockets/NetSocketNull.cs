namespace Fusion.Sockets;

internal class NetSocketNull : T
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly bool <SupportsMultiThreading>k__BackingField; //Field offset: 0x10

	public bool SupportsMultiThreading
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetSocketNull() { }

	public NetAddress Bind(NetSocket socket, NetConfig config) { }

	public bool CanFragment(NetAddress address) { }

	public NetSocket Create(NetConfig config) { }

	public void DeleteEncryptionKey(NetAddress address) { }

	public void Destroy(NetSocket netSocket) { }

	[CompilerGenerated]
	public bool get_SupportsMultiThreading() { }

	public void Initialize(NetConfig config) { }

	public bool Poll(NetSocket socket, long timeout) { }

	public int Receive(NetSocket socket, NetAddress* address, byte* buffer, int bufferLength) { }

	public int Send(NetSocket socket, NetAddress* address, byte* buffer, int bufferLength, bool reliable = null) { }

	public void SetupEncryption(byte[] key, byte[] encryptedKey) { }

}

