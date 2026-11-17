namespace Fusion.Sockets;

internal class NetSocketNative : IEnumerable<T[]>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Data>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	private const int EncryptionBufferLength = null; //Field offset: 0x0
	private EncryptionManager<NetAddress, DataEncryptor> _encryptionManager; //Field offset: 0x10
	private EncryptionToken _encryptionToken; //Field offset: 0x18
	private NetAddress _remoteEncryptionHandler; //Field offset: 0x20
	private byte* _encryptionBuffer; //Field offset: 0x38
	private readonly NetSocketFlags _flags; //Field offset: 0x40

	public bool SupportsMultiThreading
	{
		 get { } //Length: 8
	}

	public NetSocketNative(NetSocketFlags flags = null) { }

	public NetAddress Bind(NetSocket socket, NetConfig config) { }

	public bool CanFragment(NetAddress address) { }

	public NetSocket Create(NetConfig config) { }

	public void DeleteEncryptionKey(NetAddress address) { }

	public void Destroy(NetSocket netSocket) { }

	public bool get_SupportsMultiThreading() { }

	private bool HandleEncryptionIngoing(NetAddress* address, ref byte* buffer, int bufferLength, ref int received) { }

	private bool HandleEncryptionOutgoing(NetAddress* address, ref byte* buffer, ref int bufferLength) { }

	public void Initialize(NetConfig config) { }

	public bool Poll(NetSocket socket, long timeout) { }

	public int Receive(NetSocket socket, NetAddress* address, byte* buffer, int bufferLength) { }

	private void ResetEncryption() { }

	public int Send(NetSocket socket, NetAddress* address, byte* buffer, int bufferLength, bool reliable = null) { }

	public void SetupEncryption(byte[] key, byte[] encryptedKey) { }

}

