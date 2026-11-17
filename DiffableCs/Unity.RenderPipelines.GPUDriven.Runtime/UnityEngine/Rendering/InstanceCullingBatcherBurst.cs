namespace UnityEngine.Rendering;

[BurstCompile]
internal static class InstanceCullingBatcherBurst
{
	[UnmanagedFunctionPointer(2)]
	internal delegate CreateDrawBatches_00000040$PostfixBurstDelegate
	{

		public CreateDrawBatches_00000040$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld, in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances, AsyncCallback unnamed_param_9, object unnamed_param_10) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld, in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances) { }

	}

	internal static class RemoveDrawInstanceIndices_00000018$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(in NativeArray<int> drawInstanceIndicesSorted, ref NativeList<DrawInstance> drawInstances, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches) { }

	}

	internal static class UpdateMaterialData_0000003B$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(in NativeArray<EntityId> materialIDs, in NativeArray<GPUDrivenMaterialData> materialDatas, ref NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeHashSet<EntityId> changedMaterialIDs) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate UpdateMaterialData_0000003B$PostfixBurstDelegate
	{

		public UpdateMaterialData_0000003B$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeArray<EntityId> materialIDs, in NativeArray<GPUDrivenMaterialData> materialDatas, ref NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeHashSet<EntityId> changedMaterialIDs, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeArray<EntityId> materialIDs, in NativeArray<GPUDrivenMaterialData> materialDatas, ref NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeHashSet<EntityId> changedMaterialIDs) { }

	}

	internal static class UpdateMeshData_0000003C$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(in NativeArray<EntityId> meshIDs, in NativeArray<GPUDrivenMeshData> meshDatas, in NativeArray<int> subMeshOffsets, in NativeArray<GPUDrivenSubMesh> subMeshBuffer, ref NativeParallelHashMap<EntityId, MeshInfo> meshMap, ref NativeHashSet<EntityId> changedMeshIDs) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate UpdateMeshData_0000003C$PostfixBurstDelegate
	{

		public UpdateMeshData_0000003C$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeArray<EntityId> meshIDs, in NativeArray<GPUDrivenMeshData> meshDatas, in NativeArray<int> subMeshOffsets, in NativeArray<GPUDrivenSubMesh> subMeshBuffer, ref NativeParallelHashMap<EntityId, MeshInfo> meshMap, ref NativeHashSet<EntityId> changedMeshIDs, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeArray<EntityId> meshIDs, in NativeArray<GPUDrivenMeshData> meshDatas, in NativeArray<int> subMeshOffsets, in NativeArray<GPUDrivenSubMesh> subMeshBuffer, ref NativeParallelHashMap<EntityId, MeshInfo> meshMap, ref NativeHashSet<EntityId> changedMeshIDs) { }

	}


	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(CreateDrawBatches_00000040$PostfixBurstDelegate))]
	public static void CreateDrawBatches(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld, in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static void CreateDrawBatches$BurstManaged(in NativeArray<InstanceHandle> instances, ref RenderWorld renderWorld, in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances) { }

	private static DrawBatch EditDrawBatch(in DrawKey key, in GPUDrivenSubMesh subMesh, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches) { }

	private static DrawRange EditDrawRange(in RangeKey key, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges) { }

	private static void ProcessRenderer(InstanceHandle instance, ref RenderWorld renderWorld, in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(UpdateMaterialData_0000003B$PostfixBurstDelegate))]
	public static void UpdateMaterialData(in NativeArray<EntityId> materialIDs, in NativeArray<GPUDrivenMaterialData> materialDatas, ref NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeHashSet<EntityId> changedMaterialIDs) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static void UpdateMaterialData$BurstManaged(in NativeArray<EntityId> materialIDs, in NativeArray<GPUDrivenMaterialData> materialDatas, ref NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, ref NativeHashSet<EntityId> changedMaterialIDs) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(UpdateMeshData_0000003C$PostfixBurstDelegate))]
	public static void UpdateMeshData(in NativeArray<EntityId> meshIDs, in NativeArray<GPUDrivenMeshData> meshDatas, in NativeArray<int> subMeshOffsets, in NativeArray<GPUDrivenSubMesh> subMeshBuffer, ref NativeParallelHashMap<EntityId, MeshInfo> meshMap, ref NativeHashSet<EntityId> changedMeshIDs) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static void UpdateMeshData$BurstManaged(in NativeArray<EntityId> meshIDs, in NativeArray<GPUDrivenMeshData> meshDatas, in NativeArray<int> subMeshOffsets, in NativeArray<GPUDrivenSubMesh> subMeshBuffer, ref NativeParallelHashMap<EntityId, MeshInfo> meshMap, ref NativeHashSet<EntityId> changedMeshIDs) { }

}

