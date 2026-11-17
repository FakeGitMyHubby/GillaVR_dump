namespace Photon.Client;

internal class EnetChannel
{
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	private struct Node
	{
		public bool Used; //Field offset: 0x0
		public K Key; //Field offset: 0x0
		public V Val; //Field offset: 0x0
		[DebuggerBrowsable(0)]
		public int Next; //Field offset: 0x0
		[DebuggerBrowsable(0)]
		public uint Hash; //Field offset: 0x0

		private string DebuggerDisplay
		{
			 get { } //Length: 180
		}

		private string get_DebuggerDisplay() { }

	}

	internal byte ChannelNumber; //Field offset: 0x10
	internal NonAllocDictionary<int, NCommand> incomingReliableCommandsList; //Field offset: 0x18
	internal NonAllocDictionary<int, NCommand> incomingUnreliableCommandsList; //Field offset: 0x20
	internal Queue<NCommand> incomingUnsequencedCommandsList; //Field offset: 0x28
	internal NonAllocDictionary<int, NCommand> incomingUnsequencedFragments; //Field offset: 0x30
	internal List<NCommand> outgoingReliableCommandsList; //Field offset: 0x38
	internal List<NCommand> outgoingUnreliableCommandsList; //Field offset: 0x40
	internal int incomingReliableSequenceNumber; //Field offset: 0x48
	internal int incomingUnreliableSequenceNumber; //Field offset: 0x4C
	internal int outgoingReliableSequenceNumber; //Field offset: 0x50
	internal int outgoingUnreliableSequenceNumber; //Field offset: 0x54
	internal int outgoingReliableUnsequencedNumber; //Field offset: 0x58
	private int reliableUnsequencedNumbersCompletelyReceived; //Field offset: 0x5C
	private HashSet<int> reliableUnsequencedNumbersReceived; //Field offset: 0x60
	internal int highestReceivedAck; //Field offset: 0x68
	internal int lowestUnacknowledgedSequenceNumber; //Field offset: 0x6C
	private ReceiveTrackingValues SequencedReceived; //Field offset: 0x70
	private ReceiveTrackingValues UnsequencedReceived; //Field offset: 0x78

	public EnetChannel(byte channelNumber, int commandBufferSize) { }

	public bool AddSequencedIfNew(NCommand command) { }

	internal void ApplySequenceNumberModifier(int mod) { }

	public void clearAll(Pool<NCommand> commandPool) { }

	public bool ContainsReliableSequenceNumber(int reliableSequenceNumber) { }

	public bool ContainsUnreliableSequenceNumber(int unreliableSequenceNumber) { }

	public NCommand FetchReliableSequenceNumber(int reliableSequenceNumber) { }

	public NCommand FetchUnreliableSequenceNumber(int unreliableSequenceNumber) { }

	public bool GetGapBlock(out int completeSequenceNumber, int[] blocks, bool isSequenced = null) { }

	public bool QueueIncomingReliableUnsequenced(NCommand command) { }

	public void Received(NCommand inCommand) { }

	public void RemoveFragment(int reliableSequenceNumber, bool isSequenced) { }

	public bool TryGetFragment(int reliableSequenceNumber, bool isSequenced, out NCommand fragment) { }

}

