namespace Fusion;

[DefaultMember("Item")]
public struct Mask256 : IEnumerator<TValue>
{
	public static class Counters
	{

		internal static Nullable<HostProfilerCounter<int>> AreaOfInterestCellActive
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> ByteLists
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> BytesIn
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> BytesOut
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> BytesQueued
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> DestroysIn
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> DestroysOut
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> FragmentsDelivered
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> FragmentsIn
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> FragmentsLost
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> FragmentsOut
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> FragmentsQueued
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> InputDataBytes
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> InputQueue
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> InputRecvDelta
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> InputRecvDeltaDeviation
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> InputSize
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> InputSizeIn
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> InterpolationOffset
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> InterpolationOffsetDeviation
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> InterpolationSpeed
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> NetworkObjectHeaderSnapshotActive
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> NetworkObjectMetaActive
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> NetworkObjectPacketDataLists
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> ObjectChangesBytes
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> ObjectDataBytes
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> ObjectsBytesIn
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> ObjectsBytesOut
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> ObjectsIn
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> ObjectSnapshotBytes
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> ObjectsOut
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> RoundTripTime
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> RpcBytesIn
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> RpcBytesOut
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> RpcIn
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> RpcOut
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> SimulationConnectionLists
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> SimulationInputActive
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> SimulationInputDelay
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> SimulationMessageActive
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> SimulationMessagePacketDataLists
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> SimulationOffset
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> SimulationOffsetDeviation
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> SimulationPacketEnvelopeActive
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> SimulationSpeed
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> StateRecvDelta
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<float>> StateRecvDeltaDeviation
		{
			 get { } //Length: 136
		}

		internal static Nullable<HostProfilerCounter<int>> get_AreaOfInterestCellActive() { }

		internal static Nullable<HostProfilerCounter<int>> get_ByteLists() { }

		internal static Nullable<HostProfilerCounter<int>> get_BytesIn() { }

		internal static Nullable<HostProfilerCounter<int>> get_BytesOut() { }

		internal static Nullable<HostProfilerCounter<int>> get_BytesQueued() { }

		internal static Nullable<HostProfilerCounter<int>> get_DestroysIn() { }

		internal static Nullable<HostProfilerCounter<int>> get_DestroysOut() { }

		internal static Nullable<HostProfilerCounter<int>> get_FragmentsDelivered() { }

		internal static Nullable<HostProfilerCounter<int>> get_FragmentsIn() { }

		internal static Nullable<HostProfilerCounter<int>> get_FragmentsLost() { }

		internal static Nullable<HostProfilerCounter<int>> get_FragmentsOut() { }

		internal static Nullable<HostProfilerCounter<int>> get_FragmentsQueued() { }

		internal static Nullable<HostProfilerCounter<int>> get_InputDataBytes() { }

		internal static Nullable<HostProfilerCounter<int>> get_InputQueue() { }

		internal static Nullable<HostProfilerCounter<float>> get_InputRecvDelta() { }

		internal static Nullable<HostProfilerCounter<float>> get_InputRecvDeltaDeviation() { }

		internal static Nullable<HostProfilerCounter<int>> get_InputSize() { }

		internal static Nullable<HostProfilerCounter<int>> get_InputSizeIn() { }

		internal static Nullable<HostProfilerCounter<float>> get_InterpolationOffset() { }

		internal static Nullable<HostProfilerCounter<float>> get_InterpolationOffsetDeviation() { }

		internal static Nullable<HostProfilerCounter<float>> get_InterpolationSpeed() { }

		internal static Nullable<HostProfilerCounter<int>> get_NetworkObjectHeaderSnapshotActive() { }

		internal static Nullable<HostProfilerCounter<int>> get_NetworkObjectMetaActive() { }

		internal static Nullable<HostProfilerCounter<int>> get_NetworkObjectPacketDataLists() { }

		internal static Nullable<HostProfilerCounter<int>> get_ObjectChangesBytes() { }

		internal static Nullable<HostProfilerCounter<int>> get_ObjectDataBytes() { }

		internal static Nullable<HostProfilerCounter<int>> get_ObjectsBytesIn() { }

		internal static Nullable<HostProfilerCounter<int>> get_ObjectsBytesOut() { }

		internal static Nullable<HostProfilerCounter<int>> get_ObjectsIn() { }

		internal static Nullable<HostProfilerCounter<int>> get_ObjectSnapshotBytes() { }

		internal static Nullable<HostProfilerCounter<int>> get_ObjectsOut() { }

		internal static Nullable<HostProfilerCounter<float>> get_RoundTripTime() { }

		internal static Nullable<HostProfilerCounter<int>> get_RpcBytesIn() { }

		internal static Nullable<HostProfilerCounter<int>> get_RpcBytesOut() { }

		internal static Nullable<HostProfilerCounter<int>> get_RpcIn() { }

		internal static Nullable<HostProfilerCounter<int>> get_RpcOut() { }

		internal static Nullable<HostProfilerCounter<int>> get_SimulationConnectionLists() { }

		internal static Nullable<HostProfilerCounter<int>> get_SimulationInputActive() { }

		internal static Nullable<HostProfilerCounter<float>> get_SimulationInputDelay() { }

		internal static Nullable<HostProfilerCounter<int>> get_SimulationMessageActive() { }

		internal static Nullable<HostProfilerCounter<int>> get_SimulationMessagePacketDataLists() { }

		internal static Nullable<HostProfilerCounter<float>> get_SimulationOffset() { }

		internal static Nullable<HostProfilerCounter<float>> get_SimulationOffsetDeviation() { }

		internal static Nullable<HostProfilerCounter<int>> get_SimulationPacketEnvelopeActive() { }

		internal static Nullable<HostProfilerCounter<float>> get_SimulationSpeed() { }

		internal static Nullable<HostProfilerCounter<float>> get_StateRecvDelta() { }

		internal static Nullable<HostProfilerCounter<float>> get_StateRecvDeltaDeviation() { }

	}

	[FixedBuffer(typeof(long), 4)]
	[SerializeField]
	private <values>e__FixedBuffer values; //Field offset: 0x0

	public long Item
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Mask256(long a, long b = null, long c = null, long d = null) { }

	public void Clear() { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool Equals(Mask256 other) { }

	[IsReadOnly]
	public long get_Item(int i) { }

	[IsReadOnly]
	public bool GetBit(int bitIndex) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	[IsReadOnly]
	public bool IsNothing() { }

	public static Mask256 op_BitwiseAnd(Mask256 a, Mask256 b) { }

	public static Mask256 op_BitwiseOr(Mask256 a, Mask256 b) { }

	public static long op_Implicit(Mask256 mask) { }

	public static Mask256 op_Implicit(long value) { }

	public static Mask256 op_OnesComplement(Mask256 a) { }

	public void set_Item(int i, long value) { }

	public void SetBit(int bitIndex, bool set) { }

	[IsReadOnly]
	public override string ToString() { }

}

