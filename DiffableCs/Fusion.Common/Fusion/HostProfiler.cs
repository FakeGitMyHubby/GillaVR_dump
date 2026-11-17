namespace Fusion;

[Il2CppEagerStaticClassConstruction]
public sealed class HostProfiler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FieldInfo <.cctor>b__5_0() { }

	}

	public static class Markers
	{

		public static HostProfilerMarkerScope AfterSimulation() { }

		public static HostProfilerMarkerScope BeforeSimulation() { }

		public static HostProfilerMarkerScope BehaviourUpdaterAddObject() { }

		public static HostProfilerMarkerScope ClientBeforeSimulation() { }

		public static HostProfilerMarkerScope DeliverMessages() { }

		public static HostProfilerMarkerScope EncryptionSocketReceive() { }

		public static HostProfilerMarkerScope EncryptionSocketSend() { }

		public static HostProfilerMarkerScope EncryptionUnwrap() { }

		public static HostProfilerMarkerScope EncryptionWrap() { }

		public static HostProfilerMarkerScope INetworkObjectProviderAcquireInstance() { }

		public static HostProfilerMarkerScope InitializeNetworkObjectInstance() { }

		public static HostProfilerMarkerScope InvokeFixedUpdateNetwork() { }

		public static HostProfilerMarkerScope InvokeOnAfterAllTicks() { }

		public static HostProfilerMarkerScope InvokeOnAfterSimulation() { }

		public static HostProfilerMarkerScope InvokeOnBeforeAllTicks() { }

		public static HostProfilerMarkerScope InvokeOnBeforeHitboxRegistration() { }

		public static HostProfilerMarkerScope InvokeOnBeforeSimulation() { }

		public static HostProfilerMarkerScope NetworkRecv() { }

		public static HostProfilerMarkerScope NetworkSend() { }

		public static HostProfilerMarkerScope PreparePackets() { }

		public static HostProfilerMarkerScope ReplaceDataFromBlockWithTemp() { }

		public static HostProfilerMarkerScope RpcBuilderDispose() { }

		public static HostProfilerMarkerScope RpcBuilderPrepare() { }

		public static HostProfilerMarkerScope RpcBuilderSend() { }

		public static HostProfilerMarkerScope RunClientSideResimulationLoop() { }

		public static HostProfilerMarkerScope SendPackets() { }

		public static HostProfilerMarkerScope SimulationAfterTick() { }

		public static HostProfilerMarkerScope SimulationBeforeTick() { }

		public static HostProfilerMarkerScope SimulationUpdate() { }

		public static HostProfilerMarkerScope StepSimulation() { }

		public static HostProfilerMarkerScope UpdateAreaOfInterest() { }

		public static HostProfilerMarkerScope UpdateInterpolationParams() { }

		public static HostProfilerMarkerScope UpdateObjectInterpolationParams() { }

		public static HostProfilerMarkerScope UpdateObjectTimelines() { }

		public static HostProfilerMarkerScope UpdateRemotePrefabs() { }

		public static HostProfilerMarkerScope WriteUsingAllObjects() { }

		public static HostProfilerMarkerScope WriteUsingAreaOfInterest() { }

	}

	private static readonly bool IsEnabled; //Field offset: 0x0
	private static readonly HostProfilerCounter<float> _counterInterpolationOffset; //Field offset: 0x8
	private static readonly HostProfilerCounter<float> _counterInterpolationOffsetDeviation; //Field offset: 0x10
	private static readonly HostProfilerCounter<float> _counterRoundTripTime; //Field offset: 0x18
	private static readonly HostProfilerCounter<float> _counterInputRecvDelta; //Field offset: 0x20
	private static readonly HostProfilerCounter<float> _counterInputRecvDeltaDeviation; //Field offset: 0x28
	private static readonly HostProfilerCounter<float> _counterStateRecvDelta; //Field offset: 0x30
	private static readonly HostProfilerCounter<float> _counterStateRecvDeltaDeviation; //Field offset: 0x38
	private static readonly HostProfilerCounter<float> _counterSimulationInputDelay; //Field offset: 0x40
	private static readonly HostProfilerCounter<float> _counterSimulationOffset; //Field offset: 0x48
	private static readonly HostProfilerCounter<float> _counterSimulationOffsetDeviation; //Field offset: 0x50
	private static readonly HostProfilerCounter<float> _counterSimulationSpeed; //Field offset: 0x58
	private static readonly HostProfilerCounter<float> _counterInterpolationSpeed; //Field offset: 0x60
	private static readonly HostProfilerCounter<int> _counterRpcOut; //Field offset: 0x68
	private static readonly HostProfilerCounter<int> _counterRpcBytesOut; //Field offset: 0x70
	private static readonly HostProfilerCounter<int> _counterObjectsOut; //Field offset: 0x78
	private static readonly HostProfilerCounter<int> _counterObjectsBytesOut; //Field offset: 0x80
	private static readonly HostProfilerCounter<int> _counterDestroysOut; //Field offset: 0x88
	private static readonly HostProfilerCounter<int> _counterInputSize; //Field offset: 0x90
	private static readonly HostProfilerCounter<int> _counterFragmentsOut; //Field offset: 0x98
	private static readonly HostProfilerCounter<int> _counterBytesOut; //Field offset: 0xA0
	private static readonly HostProfilerCounter<int> _counterInputQueue; //Field offset: 0xA8
	private static readonly HostProfilerCounter<int> _counterBytesQueued; //Field offset: 0xB0
	private static readonly HostProfilerCounter<int> _counterFragmentsQueued; //Field offset: 0xB8
	private static readonly HostProfilerCounter<int> _counterFragmentsLost; //Field offset: 0xC0
	private static readonly HostProfilerCounter<int> _counterFragmentsDelivered; //Field offset: 0xC8
	private static readonly HostProfilerCounter<int> _counterRpcIn; //Field offset: 0xD0
	private static readonly HostProfilerCounter<int> _counterRpcBytesIn; //Field offset: 0xD8
	private static readonly HostProfilerCounter<int> _counterObjectsIn; //Field offset: 0xE0
	private static readonly HostProfilerCounter<int> _counterObjectsBytesIn; //Field offset: 0xE8
	private static readonly HostProfilerCounter<int> _counterDestroysIn; //Field offset: 0xF0
	private static readonly HostProfilerCounter<int> _counterInputSizeIn; //Field offset: 0xF8
	private static readonly HostProfilerCounter<int> _counterFragmentsIn; //Field offset: 0x100
	private static readonly HostProfilerCounter<int> _counterBytesIn; //Field offset: 0x108
	private static readonly HostProfilerCounter<int> _counterSimulationMessageActive; //Field offset: 0x110
	private static readonly HostProfilerCounter<int> _counterSimulationPacketEnvelopeActive; //Field offset: 0x118
	private static readonly HostProfilerCounter<int> _counterNetworkObjectMetaActive; //Field offset: 0x120
	private static readonly HostProfilerCounter<int> _counterNetworkObjectHeaderSnapshotActive; //Field offset: 0x128
	private static readonly HostProfilerCounter<int> _counterAreaOfInterestCellActive; //Field offset: 0x130
	private static readonly HostProfilerCounter<int> _counterSimulationInputActive; //Field offset: 0x138
	private static readonly HostProfilerCounter<int> _counterByteLists; //Field offset: 0x140
	private static readonly HostProfilerCounter<int> _counterSimulationConnectionLists; //Field offset: 0x148
	private static readonly HostProfilerCounter<int> _counterNetworkObjectPacketDataLists; //Field offset: 0x150
	private static readonly HostProfilerCounter<int> _counterSimulationMessagePacketDataLists; //Field offset: 0x158
	private static readonly HostProfilerCounter<int> _counterObjectDataBytes; //Field offset: 0x160
	private static readonly HostProfilerCounter<int> _counterObjectChangesBytes; //Field offset: 0x168
	private static readonly HostProfilerCounter<int> _counterObjectSnapshotBytes; //Field offset: 0x170
	private static readonly HostProfilerCounter<int> _counterInputDataBytes; //Field offset: 0x178
	private static readonly HostProfilerMarker _markerInvokeFixedUpdateNetwork; //Field offset: 0x180
	private static readonly HostProfilerMarker _markerInvokeOnBeforeHitboxRegistration; //Field offset: 0x188
	private static readonly HostProfilerMarker _markerClientBeforeSimulation; //Field offset: 0x190
	private static readonly HostProfilerMarker _markerRunClientSideResimulationLoop; //Field offset: 0x198
	private static readonly HostProfilerMarker _markerNetworkSend; //Field offset: 0x1A0
	private static readonly HostProfilerMarker _markerNetworkRecv; //Field offset: 0x1A8
	private static readonly HostProfilerMarker _markerDeliverMessages; //Field offset: 0x1B0
	private static readonly HostProfilerMarker _markerWriteUsingAreaOfInterest; //Field offset: 0x1B8
	private static readonly HostProfilerMarker _markerWriteUsingAllObjects; //Field offset: 0x1C0
	private static readonly HostProfilerMarker _markerStepSimulation; //Field offset: 0x1C8
	private static readonly HostProfilerMarker _markerInvokeOnBeforeSimulation; //Field offset: 0x1D0
	private static readonly HostProfilerMarker _markerInvokeOnAfterSimulation; //Field offset: 0x1D8
	private static readonly HostProfilerMarker _markerInvokeOnBeforeAllTicks; //Field offset: 0x1E0
	private static readonly HostProfilerMarker _markerInvokeOnAfterAllTicks; //Field offset: 0x1E8
	private static readonly HostProfilerMarker _markerSimulationUpdate; //Field offset: 0x1F0
	private static readonly HostProfilerMarker _markerBeforeSimulation; //Field offset: 0x1F8
	private static readonly HostProfilerMarker _markerAfterSimulation; //Field offset: 0x200
	private static readonly HostProfilerMarker _markerUpdateAreaOfInterest; //Field offset: 0x208
	private static readonly HostProfilerMarker _markerPreparePackets; //Field offset: 0x210
	private static readonly HostProfilerMarker _markerSendPackets; //Field offset: 0x218
	private static readonly HostProfilerMarker _markerSimulationBeforeTick; //Field offset: 0x220
	private static readonly HostProfilerMarker _markerSimulationAfterTick; //Field offset: 0x228
	private static readonly HostProfilerMarker _markerEncryptionWrap; //Field offset: 0x230
	private static readonly HostProfilerMarker _markerEncryptionUnwrap; //Field offset: 0x238
	private static readonly HostProfilerMarker _markerReplaceDataFromBlockWithTemp; //Field offset: 0x240
	private static readonly HostProfilerMarker _markerEncryptionSocketReceive; //Field offset: 0x248
	private static readonly HostProfilerMarker _markerEncryptionSocketSend; //Field offset: 0x250
	private static readonly HostProfilerMarker _markerRpcBuilderDispose; //Field offset: 0x258
	private static readonly HostProfilerMarker _markerRpcBuilderSend; //Field offset: 0x260
	private static readonly HostProfilerMarker _markerRpcBuilderPrepare; //Field offset: 0x268
	private static readonly HostProfilerMarker _markerUpdateRemotePrefabs; //Field offset: 0x270
	private static readonly HostProfilerMarker _markerINetworkObjectProviderAcquireInstance; //Field offset: 0x278
	private static readonly HostProfilerMarker _markerInitializeNetworkObjectInstance; //Field offset: 0x280
	private static readonly HostProfilerMarker _markerBehaviourUpdaterAddObject; //Field offset: 0x288
	private static readonly HostProfilerMarker _markerUpdateObjectTimelines; //Field offset: 0x290
	private static readonly HostProfilerMarker _markerUpdateInterpolationParams; //Field offset: 0x298
	private static readonly HostProfilerMarker _markerUpdateObjectInterpolationParams; //Field offset: 0x2A0

	private static HostProfiler() { }

	public HostProfiler() { }

	[Obsolete("No longer supported")]
	public static HostProfilerMarkerScope Begin(string name) { }

	public static HostProfilerCategory CreateCategory(string name) { }

	public static HostProfilerCounter<T> CreateCounter(string name, HostProfilerDataUnit unit, in Nullable<HostProfilerCategory> category = null, bool autoReset = null) { }

	public static HostProfilerMarker CreateMarker(string name, in Nullable<HostProfilerCategory> category = null) { }

	[Obsolete("No longer supported")]
	public static void End() { }

	private static ProfilerMarkerDataType GetMarkerDataType() { }

	private static ProfilerMarkerDataUnit GetProfilerMarkerDataUnit(HostProfilerDataUnit dataUnit) { }

	private static bool InternalCheckIfEnabled() { }

	private static HostProfilerCategory InternalCreateCategory(string name) { }

	private static HostProfilerCounter<T> InternalCreateCounter(string name, HostProfilerDataUnit unit, in HostProfilerCategory category, bool autoReset) { }

	private static HostProfilerMarker InternalCreateMarker(string name, in HostProfilerCategory category) { }

	private static HostProfilerCategory InternalGetDefaultCategory() { }

	[Obsolete("No longer supported")]
	public static HostProfilerMarkerScope Start(string name) { }

}

