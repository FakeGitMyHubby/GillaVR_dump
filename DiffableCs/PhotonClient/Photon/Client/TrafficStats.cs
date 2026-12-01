namespace Photon.Client;

public class TrafficStats : TrafficStatsBase
{
	internal readonly Stopwatch connectionStopwatch; //Field offset: 0x60
	public int LastSendOutgoingTimestamp; //Field offset: 0x68
	public int LastSendAckTimestamp; //Field offset: 0x6C
	private int <LastReceiveTimestamp>k__BackingField; //Field offset: 0x70
	private int <LastDispatchTimestamp>k__BackingField; //Field offset: 0x74
	private int <LongestDeltaBetweenDispatchCalls>k__BackingField; //Field offset: 0x78
	private int <LastDispatchDuration>k__BackingField; //Field offset: 0x7C
	private int <LongestDeltaBetweenSendOutgoingCalls>k__BackingField; //Field offset: 0x80

	public int LastDispatchDeltaTime
	{
		 get { } //Length: 44
	}

	public int LastDispatchDuration
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int LastDispatchTimestamp
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int LastReceiveDeltaTime
	{
		 get { } //Length: 44
	}

	public int LastReceiveTimestamp
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int LastSendAckDeltaTime
	{
		 get { } //Length: 44
	}

	public int LastSendOutgoingDeltaTime
	{
		 get { } //Length: 44
	}

	public int LongestDeltaBetweenDispatchCalls
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int LongestDeltaBetweenSendOutgoingCalls
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public TrafficStats(Stopwatch connectionTimeSw) { }

	internal void DispatchIncomingCommandsCalled(int timestamp) { }

	public int get_LastDispatchDeltaTime() { }

	public int get_LastDispatchDuration() { }

	public int get_LastDispatchTimestamp() { }

	public int get_LastReceiveDeltaTime() { }

	public int get_LastReceiveTimestamp() { }

	public int get_LastSendAckDeltaTime() { }

	public int get_LastSendOutgoingDeltaTime() { }

	public int get_LongestDeltaBetweenDispatchCalls() { }

	public int get_LongestDeltaBetweenSendOutgoingCalls() { }

	public void ResetMaximumCounters() { }

	internal void SendOutgoingCommandsCalled(int timestamp) { }

	internal void set_LastDispatchDuration(int value) { }

	internal void set_LastDispatchTimestamp(int value) { }

	internal void set_LastReceiveTimestamp(int value) { }

	internal void set_LongestDeltaBetweenDispatchCalls(int value) { }

	internal void set_LongestDeltaBetweenSendOutgoingCalls(int value) { }

	public TrafficStatsDelta ToDelta(TrafficStatsSnapshot reference) { }

	public TrafficStatsSnapshot ToSnapshot() { }

	public override string ToString() { }

	public string ToString(bool extended) { }

}

