namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct WriteGPUComponentDataJob : T
{
	[ReadOnly]
	public NativeArray<JaggedJobRange> JobRanges; //Field offset: 0x0
	[ReadOnly]
	public int ComponentOffsetInBytes; //Field offset: 0x10
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[ReadOnly]
	public JaggedSpan<byte> JaggedInstanceData; //Field offset: 0x18
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeArray<byte> UploadBuffer; //Field offset: 0x38

	public void Execute(int jobIndex) { }

}

