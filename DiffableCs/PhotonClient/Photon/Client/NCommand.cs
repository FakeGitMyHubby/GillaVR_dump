namespace Photon.Client;

internal class NCommand : NativeArray<T>
{
	internal const byte Ack2FeatureFlag = null; //Field offset: 0x0
	internal const byte CT_EG_ACK_UNSEQUENCED = null; //Field offset: 0x0
	internal const byte CT_EG_ACK_2 = null; //Field offset: 0x0
	internal const byte CT_EG_ACK_2_UNSEQUENCED = null; //Field offset: 0x0
	internal const byte CT_EG_ACK_2_NULL = null; //Field offset: 0x0
	internal const int HEADER_UDP_PACK_LENGTH = null; //Field offset: 0x0
	internal const int CmdSizeMinimum = null; //Field offset: 0x0
	internal const int CmdSizeAck = null; //Field offset: 0x0
	internal const int CmdSizeConnect = null; //Field offset: 0x0
	internal const int CmdSizeVerifyConnect = null; //Field offset: 0x0
	internal const int CmdSizePing = null; //Field offset: 0x0
	internal const int CmdSizeReliableHeader = null; //Field offset: 0x0
	internal const int CmdSizeUnreliableHeader = null; //Field offset: 0x0
	internal const int CmdSizeUnsequencedHeader = null; //Field offset: 0x0
	internal const int CmdSizeFragmentHeader = null; //Field offset: 0x0
	internal const int CmdSizeMaxHeader = null; //Field offset: 0x0
	internal const byte CT_EG_SEND_FRAGMENT_UNSEQUENCED = null; //Field offset: 0x0
	internal const byte CT_EG_SEND_RELIABLE_UNSEQUENCED = null; //Field offset: 0x0
	internal const int CmdSizeDisconnect = null; //Field offset: 0x0
	internal const byte CT_EG_SERVERTIME = null; //Field offset: 0x0
	internal const byte ReliableSendWindowFeatureFlag = null; //Field offset: 0x0
	internal const byte FeatureFlagsLow = null; //Field offset: 0x0
	internal const byte FV_UNRELIABLE = null; //Field offset: 0x0
	internal const byte FV_RELIABLE = null; //Field offset: 0x0
	internal const byte FV_UNRELIABLE_UNSEQUENCED = null; //Field offset: 0x0
	internal const byte FV_RELIBALE_UNSEQUENCED = null; //Field offset: 0x0
	internal const byte CT_EG_SEND_UNRELIABLE_PROCESSED = null; //Field offset: 0x0
	internal const byte CT_NONE = null; //Field offset: 0x0
	internal const byte CT_ACK = null; //Field offset: 0x0
	internal const byte CT_CONNECT = null; //Field offset: 0x0
	internal const byte CT_VERIFYCONNECT = null; //Field offset: 0x0
	internal const byte CT_DISCONNECT = null; //Field offset: 0x0
	internal const byte CT_PING = null; //Field offset: 0x0
	internal const byte CT_SENDRELIABLE = null; //Field offset: 0x0
	internal const byte CT_SENDUNRELIABLE = null; //Field offset: 0x0
	internal const byte CT_SENDFRAGMENT = null; //Field offset: 0x0
	internal const byte CT_SENDUNSEQUENCED = null; //Field offset: 0x0
	internal byte commandFlags; //Field offset: 0x10
	internal byte commandType; //Field offset: 0x11
	internal byte commandChannelID; //Field offset: 0x12
	internal int reliableSequenceNumber; //Field offset: 0x14
	internal int unreliableSequenceNumber; //Field offset: 0x18
	internal int unsequencedGroupNumber; //Field offset: 0x1C
	internal byte reservedByte; //Field offset: 0x20
	internal int startSequenceNumber; //Field offset: 0x24
	internal int fragmentCount; //Field offset: 0x28
	internal int fragmentNumber; //Field offset: 0x2C
	internal int totalLength; //Field offset: 0x30
	internal int fragmentOffset; //Field offset: 0x34
	internal int fragmentsRemaining; //Field offset: 0x38
	internal int fragmentBytesRemaining; //Field offset: 0x3C
	internal int commandSentTime; //Field offset: 0x40
	internal byte commandSentCount; //Field offset: 0x44
	internal int roundTripTimeout; //Field offset: 0x48
	internal int timeoutTime; //Field offset: 0x4C
	internal int ackReceivedReliableSequenceNumber; //Field offset: 0x50
	internal int ackReceivedSentTime; //Field offset: 0x54
	internal int TimeOfReceive; //Field offset: 0x58
	internal int datagramSentTime; //Field offset: 0x5C
	internal int Size; //Field offset: 0x60
	internal StreamBuffer Payload; //Field offset: 0x68

	protected internal bool IsFlaggedReliable
	{
		 get { } //Length: 32
	}

	protected internal bool IsFlaggedUnsequenced
	{
		 get { } //Length: 12
	}

	protected internal int SizeOfPayload
	{
		 get { } //Length: 20
	}

	public NCommand() { }

	public int CompareTo(NCommand other) { }

	internal static void CreateAck(byte[] buffer, int offset, NCommand commandToAck, int sentTime) { }

	internal static void CreateAck2(byte[] buffer, int offset, byte channelId, int completeSequence, int gapBlock, byte gapBlockOffset, int sentTime, bool isSequenced) { }

	public void FreePayload() { }

	protected internal bool get_IsFlaggedReliable() { }

	protected internal bool get_IsFlaggedUnsequenced() { }

	protected internal int get_SizeOfPayload() { }

	internal void Initialize(EnetPeer peer, byte commandType, StreamBuffer payload, byte channel, ConnectionStateValue connectionStateForDisconnect = null) { }

	internal bool Initialize(EnetPeer peer, byte[] inBuff, ref int readingOffset, int dataLength, int timeOfReceive, int datagramSentTime) { }

	public void Reset() { }

	internal byte[] Serialize() { }

	internal void SerializeHeader(byte[] buffer, ref int bufferIndex) { }

	public override string ToString() { }

	public string ToString(bool full = null) { }

}

