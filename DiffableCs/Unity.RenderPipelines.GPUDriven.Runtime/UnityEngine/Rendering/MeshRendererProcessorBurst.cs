namespace UnityEngine.Rendering;

[BurstCompile]
internal static class MeshRendererProcessorBurst
{
	internal static class AnyInstanceUseBlendProbes_0000032B$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static bool Invoke(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate AnyInstanceUseBlendProbes_0000032B$PostfixBurstDelegate
	{

		public AnyInstanceUseBlendProbes_0000032B$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

		public virtual bool EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual bool Invoke(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld) { }

	}

	internal static class BuildGPUComponentOverrideUploadSources_0000032A$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(in NativeReference<GPUArchetypeManager> archetypeManager, in NativeArray<GPUComponentJaggedUpdate> componentUpdates, ref NativeArray<GPUComponentUploadSource> uploadSources, GPUComponentSet* overrideComponentSet) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate BuildGPUComponentOverrideUploadSources_0000032A$PostfixBurstDelegate
	{

		public BuildGPUComponentOverrideUploadSources_0000032A$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeReference<GPUArchetypeManager> archetypeManager, in NativeArray<GPUComponentJaggedUpdate> componentUpdates, ref NativeArray<GPUComponentUploadSource> uploadSources, GPUComponentSet* overrideComponentSet, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeReference<GPUArchetypeManager> archetypeManager, in NativeArray<GPUComponentJaggedUpdate> componentUpdates, ref NativeArray<GPUComponentUploadSource> uploadSources, GPUComponentSet* overrideComponentSet) { }

	}

	internal static class ComputeInstanceGPUArchetypes_00000329$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, MeshRendererUpdateBatch* updateBatch, in GPUComponentSet overrideComponentSet, bool useSharedGPUArchetype, ref NativeArray<GPUArchetypeHandle> archetypes) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate ComputeInstanceGPUArchetypes_00000329$PostfixBurstDelegate
	{

		public ComputeInstanceGPUArchetypes_00000329$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, MeshRendererUpdateBatch* updateBatch, in GPUComponentSet overrideComponentSet, bool useSharedGPUArchetype, ref NativeArray<GPUArchetypeHandle> archetypes, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, MeshRendererUpdateBatch* updateBatch, in GPUComponentSet overrideComponentSet, bool useSharedGPUArchetype, ref NativeArray<GPUArchetypeHandle> archetypes) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate DidGPUArchetypeChange_0000032C$PostfixBurstDelegate
	{

		public DidGPUArchetypeChange_0000032C$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, in NativeArray<InstanceHandle> instances, MeshRendererUpdateBatch* updateBatch, ref RenderWorld renderWorld, in GPUComponentSet overrideComponentSet, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public virtual bool EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual bool Invoke(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, in NativeArray<InstanceHandle> instances, MeshRendererUpdateBatch* updateBatch, ref RenderWorld renderWorld, in GPUComponentSet overrideComponentSet) { }

	}

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	private struct FindRenderersFromMaterialOrMeshJob : IEnumerable<T>
	{
		public const int k_BatchSize = null; //Field offset: 0x0
		[ReadOnly]
		public RenderWorld renderWorld; //Field offset: 0x0
		[ReadOnly]
		public NativeHashSet<EntityId> materialIDs; //Field offset: 0x1D0
		[ReadOnly]
		public NativeHashSet<EntityId> meshIDs; //Field offset: 0x1D8
		[ReadOnly]
		public NativeArray<EntityId> sortedExcludeRendererIDs; //Field offset: 0x1E0
		[WriteOnly]
		public ParallelWriter<EntityId> selectedRenderIDsForMaterials; //Field offset: 0x1F0
		[WriteOnly]
		public ParallelWriter<EntityId> selectedRenderIDsForMeshes; //Field offset: 0x1F8

		public void Execute(int startIndex, int count) { }

	}


	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(AnyInstanceUseBlendProbes_0000032B$PostfixBurstDelegate))]
	public static bool AnyInstanceUseBlendProbes(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static bool AnyInstanceUseBlendProbes$BurstManaged(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(BuildGPUComponentOverrideUploadSources_0000032A$PostfixBurstDelegate))]
	public static void BuildGPUComponentOverrideUploadSources(in NativeReference<GPUArchetypeManager> archetypeManager, in NativeArray<GPUComponentJaggedUpdate> componentUpdates, ref NativeArray<GPUComponentUploadSource> uploadSources, GPUComponentSet* overrideComponentSet) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static void BuildGPUComponentOverrideUploadSources$BurstManaged(in NativeReference<GPUArchetypeManager> archetypeManager, in NativeArray<GPUComponentJaggedUpdate> componentUpdates, ref NativeArray<GPUComponentUploadSource> uploadSources, GPUComponentSet* overrideComponentSet) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(ComputeInstanceGPUArchetypes_00000329$PostfixBurstDelegate))]
	public static void ComputeInstanceGPUArchetypes(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, MeshRendererUpdateBatch* updateBatch, in GPUComponentSet overrideComponentSet, bool useSharedGPUArchetype, ref NativeArray<GPUArchetypeHandle> archetypes) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static void ComputeInstanceGPUArchetypes$BurstManaged(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, MeshRendererUpdateBatch* updateBatch, in GPUComponentSet overrideComponentSet, bool useSharedGPUArchetype, ref NativeArray<GPUArchetypeHandle> archetypes) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(DidGPUArchetypeChange_0000032C$PostfixBurstDelegate))]
	public static bool DidGPUArchetypeChange(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, in NativeArray<InstanceHandle> instances, MeshRendererUpdateBatch* updateBatch, ref RenderWorld renderWorld, in GPUComponentSet overrideComponentSet) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static bool DidGPUArchetypeChange$BurstManaged(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, in NativeArray<InstanceHandle> instances, MeshRendererUpdateBatch* updateBatch, ref RenderWorld renderWorld, in GPUComponentSet overrideComponentSet) { }

}

