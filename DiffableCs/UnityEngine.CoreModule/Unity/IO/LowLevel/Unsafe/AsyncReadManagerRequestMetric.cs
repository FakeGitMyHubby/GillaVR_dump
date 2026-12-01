namespace Unity.IO.LowLevel.Unsafe;

public struct AsyncReadManagerRequestMetric
{
	private readonly string <AssetName>k__BackingField; //Field offset: 0x0
	private readonly string <FileName>k__BackingField; //Field offset: 0x8
	private readonly ulong <OffsetBytes>k__BackingField; //Field offset: 0x10
	private readonly ulong <SizeBytes>k__BackingField; //Field offset: 0x18
	private readonly ulong <AssetTypeId>k__BackingField; //Field offset: 0x20
	private readonly ulong <CurrentBytesRead>k__BackingField; //Field offset: 0x28
	private readonly uint <BatchReadCount>k__BackingField; //Field offset: 0x30
	private readonly bool <IsBatchRead>k__BackingField; //Field offset: 0x34
	private readonly ProcessingState <State>k__BackingField; //Field offset: 0x38
	private readonly FileReadType <ReadType>k__BackingField; //Field offset: 0x3C
	private readonly Priority <PriorityLevel>k__BackingField; //Field offset: 0x40
	private readonly AssetLoadingSubsystem <Subsystem>k__BackingField; //Field offset: 0x44
	private readonly double <RequestTimeMicroseconds>k__BackingField; //Field offset: 0x48
	private readonly double <TimeInQueueMicroseconds>k__BackingField; //Field offset: 0x50
	private readonly double <TotalTimeMicroseconds>k__BackingField; //Field offset: 0x58

}

