namespace Unity.IO.LowLevel.Unsafe;

public class AsyncReadManagerMetricsFilters
{
	internal ulong[] TypeIDs; //Field offset: 0x10
	internal ProcessingState[] States; //Field offset: 0x18
	internal FileReadType[] ReadTypes; //Field offset: 0x20
	internal Priority[] PriorityLevels; //Field offset: 0x28
	internal AssetLoadingSubsystem[] Subsystems; //Field offset: 0x30

}

