namespace UnityEngine.Rendering;

internal struct GPUComponentSet : T, IEnumerable<TSource>, T
{
	internal static class CreateDrawBatches_00000040$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld, in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances) { }

	}

	[CompilerGenerated]
	private ulong <componentsMask>k__BackingField; //Field offset: 0x0

	public ulong componentsMask
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool isEmpty
	{
		 get { } //Length: 92
	}

	private static GPUComponentSet() { }

	public GPUComponentSet(NativeArray<GPUComponentHandle> components) { }

	public void Add(GPUComponentHandle componentHandle) { }

	public void AddRange(NativeArray<GPUComponentHandle> components) { }

	public void AddSet(GPUComponentSet componentSet) { }

	public int CompareTo(GPUComponentSet other) { }

	public bool Equals(GPUComponentSet other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_componentsMask() { }

	public bool get_isEmpty() { }

	public GPUComponentHandle GetComponentByIndex(int index) { }

	public NativeList<GPUComponentHandle> GetComponents(Allocator allocator) { }

	public int GetComponentsCount() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__15))]
	public IEnumerator GetEnumerator() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_componentsMask(ulong value) { }

}

