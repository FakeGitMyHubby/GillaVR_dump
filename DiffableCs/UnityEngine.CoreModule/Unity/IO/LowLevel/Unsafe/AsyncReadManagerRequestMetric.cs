namespace Unity.IO.LowLevel.Unsafe;

[NativeConditional("ENABLE_PROFILER")]
[RequiredByNativeCode]
public struct AsyncReadManagerRequestMetric
{
	[CompilerGenerated]
	private readonly string <AssetName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <FileName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ulong <OffsetBytes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ulong <SizeBytes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ulong <AssetTypeId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ulong <CurrentBytesRead>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly uint <BatchReadCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsBatchRead>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly ProcessingState <State>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly FileReadType <ReadType>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Priority <PriorityLevel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly AssetLoadingSubsystem <Subsystem>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly double <RequestTimeMicroseconds>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly double <TimeInQueueMicroseconds>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly double <TotalTimeMicroseconds>k__BackingField; //Field offset: 0x58

}

