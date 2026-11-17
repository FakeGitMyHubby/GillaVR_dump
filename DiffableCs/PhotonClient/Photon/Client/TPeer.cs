namespace Photon.Client;

internal class TPeer : PeerBase
{
	public class ThreadSafeRandom
	{
		private static readonly Random _r; //Field offset: 0x0

		private static ThreadSafeRandom() { }

		public ThreadSafeRandom() { }

		public static int Next() { }

		public static int Next(int maxValue) { }

	}

	internal const int TCP_HEADER_BYTES = null; //Field offset: 0x0
	internal const int MSG_HEADER_BYTES = null; //Field offset: 0x0
	public const int ALL_HEADER_BYTES = null; //Field offset: 0x0
	internal static readonly byte[] tcpFramedMessageHead; //Field offset: 0x0
	internal static readonly byte[] tcpMsgHead; //Field offset: 0x8
	private Queue<IncomingMessage> incomingList; //Field offset: 0x120
	internal Queue<StreamBuffer> outgoingStream; //Field offset: 0x128
	private StreamBuffer pendingSendBuffer; //Field offset: 0x130
	private int dispatchArrivalTime; //Field offset: 0x138
	private int lastPingActivity; //Field offset: 0x13C
	private readonly ParameterDictionary pingParamDict; //Field offset: 0x140
	protected internal bool DoFraming; //Field offset: 0x148

	internal override int QueuedIncomingCommandsCount
	{
		 get { } //Length: 72
	}

	internal override int QueuedOutgoingCommandsCount
	{
		 get { } //Length: 72
	}

	private static TPeer() { }

	internal TPeer() { }

	private void ClearIncomingList() { }

	private void ClearOutgoingList() { }

	internal override bool Connect(string serverAddress, string proxyServerAddress, string appID, object photonToken) { }

	private void Disconnect() { }

	internal override void Disconnect(bool queueStatusChangeCallback = null) { }

	internal override bool DispatchIncomingCommands() { }

	private void EnqueueInit(byte[] initRequestBytes) { }

	internal bool EnqueueMessageAsPayload(DeliveryMode deliveryMode, StreamBuffer opMessage, byte channelId) { }

	internal override bool EnqueuePhotonMessage(StreamBuffer opBytes, SendOptions sendParams) { }

	internal override void FetchServerTimestamp() { }

	internal override int get_QueuedIncomingCommandsCount() { }

	internal override int get_QueuedOutgoingCommandsCount() { }

	internal override bool IsTransportEncrypted() { }

	private void ReadPingResult(byte[] inbuff) { }

	protected internal void ReadPingResult(OperationResponse operationResponse) { }

	internal override void ReceiveIncomingCommands(byte[] inbuff, int dataLength) { }

	internal override void Reset() { }

	internal override bool SendAcksOnly() { }

	private PhotonSocketError SendBuffer(StreamBuffer msg) { }

	internal PhotonSocketError SendData(byte[] data, int length) { }

	internal override bool SendOutgoingCommands() { }

	internal void SendPing(bool sendImmediately = null) { }

	internal override void SimulateTimeoutDisconnect(bool queueStatusChangeCallback = null) { }

}

