namespace UnityEngine.Rendering;

[BurstCompile]
internal static class InstanceDataSystemBurst
{
	internal static class AllocateInstances_00000142$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(InstanceAllocatorVariant allocVariant, in JaggedSpan<EntityId> jaggedInstanceIDs, in NativeArray<GPUArchetypeHandle> archetypes, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeArray<InstanceHandle> instances, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate AllocateInstances_00000142$PostfixBurstDelegate
	{

		public AllocateInstances_00000142$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(InstanceAllocatorVariant allocVariant, in JaggedSpan<EntityId> jaggedInstanceIDs, in NativeArray<GPUArchetypeHandle> archetypes, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeArray<InstanceHandle> instances, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap, AsyncCallback unnamed_param_7, object unnamed_param_8) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(InstanceAllocatorVariant allocVariant, in JaggedSpan<EntityId> jaggedInstanceIDs, in NativeArray<GPUArchetypeHandle> archetypes, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeArray<InstanceHandle> instances, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate ComputeTotalTreeCount_00000144$PostfixBurstDelegate
	{

		public ComputeTotalTreeCount_00000144$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeArray<InternalMeshRendererSettings> rendererSettings, AsyncCallback unnamed_param_1, object unnamed_param_2) { }

		public virtual int EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual int Invoke(in NativeArray<InternalMeshRendererSettings> rendererSettings) { }

	}

	internal static class FreeInstances_00000143$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(in NativeArray<InstanceHandle> instances, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate FreeInstances_00000143$PostfixBurstDelegate
	{

		public FreeInstances_00000143$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeArray<InstanceHandle> instances, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeArray<InstanceHandle> instances, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	}

	public enum GPUCapacityResizingPolicy : int
	{
		DoubleOnGrow = null,
		DoubleOnGrow_HalveOnQuarterShrink = null,
	}


	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(AllocateInstances_00000142$PostfixBurstDelegate))]
	public static void AllocateInstances(InstanceAllocatorVariant allocVariant, in JaggedSpan<EntityId> jaggedInstanceIDs, in NativeArray<GPUArchetypeHandle> archetypes, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeArray<InstanceHandle> instances, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static void AllocateInstances$BurstManaged(InstanceAllocatorVariant allocVariant, in JaggedSpan<EntityId> jaggedInstanceIDs, in NativeArray<GPUArchetypeHandle> archetypes, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeArray<InstanceHandle> instances, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	private static void AllocOnly(in JaggedSpan<EntityId> jaggedInstanceIDs, in NativeArray<GPUArchetypeHandle> archetypes, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeArray<InstanceHandle> instances, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	private static void AllocOnlyIteration(NativeArray<EntityId> instanceIDSection, int absoluteIndex, int localIndex, in NativeArray<GPUArchetypeHandle> archetypes, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeArray<InstanceHandle> instances, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	private static void AllocOrGPURealloc(in JaggedSpan<EntityId> jaggedInstanceIDs, in NativeArray<GPUArchetypeHandle> archetypes, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeArray<InstanceHandle> instances, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(ComputeTotalTreeCount_00000144$PostfixBurstDelegate))]
	public static int ComputeTotalTreeCount(in NativeArray<InternalMeshRendererSettings> rendererSettings) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static int ComputeTotalTreeCount$BurstManaged(in NativeArray<InternalMeshRendererSettings> rendererSettings) { }

	private static GPUArchetypeHandle FetchArchetype(in NativeArray<GPUArchetypeHandle> archetypes, int index) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(FreeInstances_00000143$PostfixBurstDelegate))]
	public static void FreeInstances(in NativeArray<InstanceHandle> instances, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static void FreeInstances$BurstManaged(in NativeArray<InstanceHandle> instances, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeParallelHashMap<EntityId, InstanceHandle> rendererToInstanceMap) { }

	private static void GPUReallocOnly(in NativeArray<GPUArchetypeHandle> archetypes, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld, ref NativeArray<InstanceHandle> instances) { }

	private static void GPUReallocOnlyIteration(InstanceHandle instance, GPUArchetypeHandle archetype, InstanceAllocators* instanceAllocators, ref RenderWorld renderWorld) { }

}

