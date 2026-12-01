namespace Photon.Client;

public class SocketTcpAsync : PhotonSocket, NativeArray<EntityId>
{
	public enum GpType : byte
	{
		Unknown = null,
		Boolean = null,
		Byte = null,
		Short = null,
		Float = null,
		Double = null,
		String = null,
		Null = null,
		CompressedInt = null,
		CompressedLong = null,
		Int1 = null,
		Int1_ = null,
		Int2 = null,
		Int2_ = null,
		L1 = null,
		L1_ = null,
		L2 = null,
		L2_ = null,
		Custom = null,
		CustomTypeSlim = null,
		Dictionary = null,
		Hashtable = null,
		ObjectArray = null,
		OperationRequest = null,
		OperationResponse = null,
		EventData = null,
		BooleanFalse = null,
		BooleanTrue = null,
		ShortZero = null,
		IntZero = null,
		LongZero = null,
		FloatZero = null,
		DoubleZero = null,
		ByteZero = null,
		Array = null,
		BooleanArray = null,
		ByteArray = null,
		ShortArray = null,
		DoubleArray = null,
		FloatArray = null,
		StringArray = null,
		HashtableArray = null,
		DictionaryArray = null,
		CustomTypeArray = null,
		CompressedIntArray = null,
		CompressedLongArray = null,
	}

	private Socket sock; //Field offset: 0x60
	private readonly object syncer; //Field offset: 0x68

	public SocketTcpAsync(PeerBase npeer) { }

	public override bool Connect() { }

	public override bool Disconnect() { }

	public void Dispose() { }

	internal void DnsAndConnect() { }

	protected override void Finalize() { }

	public override PhotonSocketError Receive(out byte[] data) { }

	private void ReceiveAsync(ReceiveContext context = null) { }

	private void ReceiveAsync(IAsyncResult ar) { }

	public override PhotonSocketError Send(byte[] data, int length) { }

}

