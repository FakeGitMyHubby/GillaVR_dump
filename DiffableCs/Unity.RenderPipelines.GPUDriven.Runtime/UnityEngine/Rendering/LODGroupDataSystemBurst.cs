namespace UnityEngine.Rendering;

internal static class LODGroupDataSystemBurst
{
	public struct <transitionDistances>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	internal delegate FreeLODGroupData_00000152$PostfixBurstDelegate
	{

		public FreeLODGroupData_00000152$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeArray<EntityId> destroyedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public virtual int EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual int Invoke(in NativeArray<EntityId> destroyedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles) { }

	}

	internal static class GetOrAllocateLODGroupDataInstances_00000151$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static int Invoke(in JaggedSpan<EntityId> jaggedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeList<LODGroupCullingData> lodGroupCullingData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex> lodGroupInstances) { }

	}

	internal delegate GetOrAllocateLODGroupDataInstances_00000151$PostfixBurstDelegate
	{

		public GetOrAllocateLODGroupDataInstances_00000151$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in JaggedSpan<EntityId> jaggedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeList<LODGroupCullingData> lodGroupCullingData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex> lodGroupInstances, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public virtual int EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual int Invoke(in JaggedSpan<EntityId> jaggedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeList<LODGroupCullingData> lodGroupCullingData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex> lodGroupInstances) { }

	}


	public static int FreeLODGroupData(in NativeArray<EntityId> destroyedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles) { }

	internal static int FreeLODGroupData$BurstManaged(in NativeArray<EntityId> destroyedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles) { }

	public static int GetOrAllocateLODGroupDataInstances(in JaggedSpan<EntityId> jaggedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeList<LODGroupCullingData> lodGroupCullingData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex> lodGroupInstances) { }

	internal static int GetOrAllocateLODGroupDataInstances$BurstManaged(in JaggedSpan<EntityId> jaggedLODGroups, ref NativeList<LODGroupData> lodGroupsData, ref NativeList<LODGroupCullingData> lodGroupCullingData, ref NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash, ref NativeList<GPUInstanceIndex> freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex> lodGroupInstances) { }

}

