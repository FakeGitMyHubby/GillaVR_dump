namespace Photon.Client;

internal class EnetPeer : PeerBase
{
	internal struct GapBlock
	{
		internal byte Offset; //Field offset: 0x0
		internal int Block; //Field offset: 0x4

	}

	public class ReceiveTrackingValues
	{
		internal bool ReceivedReliableCommandSincePreviousAck2; //Field offset: 0x10
		internal HashSet<int> receivedReliableSequenceNumbers; //Field offset: 0x18
		internal int reliableSequencedNumbersCompletelyReceived; //Field offset: 0x20
		internal int reliableSequencedNumbersHighestReceived; //Field offset: 0x24

		public ReceiveTrackingValues() { }

	}

	private const int CRC_LENGTH = null; //Field offset: 0x0
	protected internal const short PeerIdForConnect = null; //Field offset: 0x0
	protected internal const short PeerIdForConnectTrace = null; //Field offset: 0x0
	private const int SendWindowSkipsMax = null; //Field offset: 0x0
	internal const int UnsequencedResyncAfter = null; //Field offset: 0x0
	internal static readonly byte[] udpHeader0xF3; //Field offset: 0x0
	internal const int UnsequencedWindowSize = null; //Field offset: 0x0
	internal const int UnsequencedWindowsFree = null; //Field offset: 0x0
	private const byte ControlChannelNumber = null; //Field offset: 0x0
	private const int EncryptedDataGramHeaderSize = null; //Field offset: 0x0
	private const int EncryptedHeaderSize = null; //Field offset: 0x0
	private const int MaxFragmentCount = null; //Field offset: 0x0
	internal Pool<NCommand> nCommandPool; //Field offset: 0x120
	private List<NCommand> sentReliableCommands; //Field offset: 0x128
	private bool SendWindowUpdateRequired; //Field offset: 0x130
	private StreamBuffer outgoingAcknowledgementsBuffer; //Field offset: 0x138
	internal readonly int[] unsequencedWindow; //Field offset: 0x140
	internal int outgoingUnsequencedGroupNumber; //Field offset: 0x148
	internal int incomingUnsequencedGroupNumber; //Field offset: 0x14C
	private int unsequencedGroupsDroppedInARow; //Field offset: 0x150
	private byte udpCommandCount; //Field offset: 0x154
	private byte[] udpBuffer; //Field offset: 0x158
	private int udpBufferIndex; //Field offset: 0x160
	private byte[] bufferForEncryption; //Field offset: 0x168
	private bool udpBufferEncryptedLayout; //Field offset: 0x170
	private int commandBufferSize; //Field offset: 0x174
	internal int challenge; //Field offset: 0x178
	internal int serverSentTime; //Field offset: 0x17C
	private int datagramEncryptedConnectionBackValue; //Field offset: 0x180
	private EnetChannel[] channelArray; //Field offset: 0x188
	private Queue<int> commandsToRemove; //Field offset: 0x190
	private ConcurrentQueue<NCommand> CommandQueue; //Field offset: 0x198
	private ConcurrentQueue<NCommand> AckQueue; //Field offset: 0x1A0
	private int fragmentLength; //Field offset: 0x1A8
	private int fragmentLengthDatagramEncrypt; //Field offset: 0x1AC
	private int fragmentLengthMtuValue; //Field offset: 0x1B0
	private readonly object datagramAccessLockObject; //Field offset: 0x1B8
	private int[] lowestSentSequenceNumber; //Field offset: 0x1C0
	private int[] gapBlocks; //Field offset: 0x1C8
	private readonly List<NCommand> toRemove; //Field offset: 0x1D0
	private readonly List<int> toRemoveIndices; //Field offset: 0x1D8

	private bool DatagramEncryptedConnection
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	internal override int QueuedIncomingCommandsCount
	{
		 get { } //Length: 444
	}

	internal override int QueuedOutgoingCommandsCount
	{
		 get { } //Length: 664
	}

	private bool useAck2
	{
		 get { } //Length: 60
	}

	private static EnetPeer() { }

	internal EnetPeer() { }

	[CompilerGenerated]
	private void <ExecuteCommand>b__86_0() { }

	[CompilerGenerated]
	private void <ExecuteCommand>b__86_1() { }

	[CompilerGenerated]
	private void <SendOutgoingCommands>b__64_0() { }

	internal void ApplyRandomizedSequenceNumbers() { }

	private int CalculateInitialOffset() { }

	private int CalculatePacketSize(int inSize) { }

	internal string CommandListToString(NCommand[] list) { }

	internal override bool Connect(string ipport, string proxyServerAddress, string appID, object photonToken) { }

	internal bool CreateAndEnqueueCommand(byte commandType, StreamBuffer payload, byte channelNumber) { }

	internal override void Disconnect(bool queueStatusChangeCallback = null) { }

	private void DispatchAckQueue() { }

	private void DispatchCommandQueue() { }

	internal override bool DispatchIncomingCommands() { }

	private void DropFragmentSeries(EnetChannel channel, int startSequenceNumber, int fragmentCount, bool isSequencedFragment) { }

	internal override bool EnqueuePhotonMessage(StreamBuffer opBytes, SendOptions sendParams) { }

	internal void ExecuteCommand(NCommand command) { }

	internal override void FetchServerTimestamp() { }

	private bool get_DatagramEncryptedConnection() { }

	internal override int get_QueuedIncomingCommandsCount() { }

	internal override int get_QueuedOutgoingCommandsCount() { }

	private bool get_useAck2() { }

	private EnetChannel GetChannel(byte channelNumber) { }

	private int GetFragmentLength() { }

	private static bool IsAckCommand(byte commandType) { }

	private bool IsOutgoingDatagramFull() { }

	internal override bool IsTransportEncrypted() { }

	private void MoveUnsequencedWindowTo(int windowBaseGroupNumber) { }

	internal bool QueueIncomingCommand(NCommand command) { }

	internal void QueueOutgoingAcknowledgement(NCommand readCommand, int sendTime) { }

	internal void QueueOutgoingReliableCommand(NCommand command) { }

	internal void QueueOutgoingUnreliableCommand(NCommand command) { }

	internal void QueueSentCommand(NCommand command, bool commandIsAlreadyInSentQueue = null) { }

	internal override void ReceiveIncomingCommands(byte[] inBuff, int inDataLength) { }

	internal NCommand RemoveSentReliableCommand(int ackReceivedReliableSequenceNumber, int ackReceivedChannel, bool isUnsequenced) { }

	internal override void Reset() { }

	internal override bool SendAcksOnly() { }

	internal void SendData(byte[] data, int length) { }

	private void SendDataEncrypted(byte[] data, int length) { }

	internal override bool SendOutgoingCommands() { }

	internal bool SendOutgoingCommands(bool sendAcksOnly) { }

	private void SendToSocket(byte[] data, int length) { }

	internal int SerializeAckToBuffer() { }

	private bool SerializeCommandToBuffer(NCommand command, bool commandIsInSentQueue = null) { }

	internal int SerializeToBuffer(List<NCommand> commandList, int channelSequenceLimit) { }

	private void set_DatagramEncryptedConnection(bool value) { }

	internal override void SimulateTimeoutDisconnect(bool queueStatusChangeCallback = null) { }

	private void UpdateSendWindow() { }

}

