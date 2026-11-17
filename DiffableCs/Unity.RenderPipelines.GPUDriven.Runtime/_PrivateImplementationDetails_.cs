//Type is in global namespace

[CompilerGenerated]
internal sealed class <PrivateImplementationDetails>
{
	internal struct __StaticArrayInitTypeSize=7272
	{

	}

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal struct RadixSortBucketSortJob`1 : T
	{
		[ReadOnly]
		public int radix; //Field offset: 0x0
		[ReadOnly]
		public int batchSize; //Field offset: 0x0
		[ReadOnly]
		public ParallelSortValueType valueType; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		[ReadOnly]
		public NativeArray<T> array; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		public NativeArray<int> indices; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		[NoAlias]
		public NativeArray<T> arraySorted; //Field offset: 0x0

		public void Execute(int index) { }

	}

	internal static readonly __StaticArrayInitTypeSize=9555 9ACBF5CD665B8001E3D4659F64A07E6206C6AC5F981461067C7DE8B6C6F02AF1; //Field offset: 0x0 || Has Field RVA (address hidden for diffability)
	internal static readonly __StaticArrayInitTypeSize=7272 EC7E2BC1456E1A60017823B5473BEEAAF169176B3EFCEB2B38499736E04611F8; //Field offset: 0x2553 || Has Field RVA (address hidden for diffability)

}

