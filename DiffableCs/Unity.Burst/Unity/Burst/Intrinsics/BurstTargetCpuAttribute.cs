namespace Unity.Burst.Intrinsics;

internal sealed class BurstTargetCpuAttribute : Attribute
{
	public readonly BurstTargetCpu TargetCpu; //Field offset: 0x10

	public BurstTargetCpuAttribute(BurstTargetCpu TargetCpu) { }

}

