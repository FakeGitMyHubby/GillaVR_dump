namespace UnityEngine.Rendering;

internal static class WorldProcessorBurst
{
	public enum BlendProbesUsage : int
	{
		Unknown = null,
		AllEnabled = null,
		AllDisabled = null,
	}

	internal static class ClassifyMaterials_0000036D$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, in NativeArray<EntityId> allChangedMaterials, in NativeArray<EntityId> allDestroyedMaterials, out NativeList<EntityId> supportedChangedMaterials, out NativeList<EntityId> unsupportedChangedMaterials, out NativeList<EntityId> destroyedMaterials, out NativeList<GPUDrivenMaterialData> supportedChangedMaterialDatas, Allocator allocator) { }

	}

	internal delegate ClassifyMaterials_0000036D$PostfixBurstDelegate
	{

		public ClassifyMaterials_0000036D$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, in NativeArray<EntityId> allChangedMaterials, in NativeArray<EntityId> allDestroyedMaterials, out NativeList<EntityId> supportedChangedMaterials, out NativeList<EntityId> unsupportedChangedMaterials, out NativeList<EntityId> destroyedMaterials, out NativeList<GPUDrivenMaterialData> supportedChangedMaterialDatas, Allocator allocator, AsyncCallback unnamed_param_8, object unnamed_param_9) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, in NativeArray<EntityId> allChangedMaterials, in NativeArray<EntityId> allDestroyedMaterials, out NativeList<EntityId> supportedChangedMaterials, out NativeList<EntityId> unsupportedChangedMaterials, out NativeList<EntityId> destroyedMaterials, out NativeList<GPUDrivenMaterialData> supportedChangedMaterialDatas, Allocator allocator) { }

	}

	internal static class FindOnlyUsedMeshes_0000036E$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeArray<EntityId> changedMeshes, Allocator allocator, out NativeList<EntityId> usedMeshes) { }

	}

	internal delegate FindOnlyUsedMeshes_0000036E$PostfixBurstDelegate
	{

		public FindOnlyUsedMeshes_0000036E$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeArray<EntityId> changedMeshes, Allocator allocator, out NativeList<EntityId> usedMeshes, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeArray<EntityId> changedMeshes, Allocator allocator, out NativeList<EntityId> usedMeshes) { }

	}

	internal delegate FindUnsupportedRenderers_0000036F$PostfixBurstDelegate
	{

		public FindUnsupportedRenderers_0000036F$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeArray<EntityId> unsupportedMaterials, in NativeArray<EmbeddedArray32<EntityId>> materialArrays, in NativeArray<EntityId> renderers, ref NativeList<EntityId> unsupportedRenderers, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeArray<EntityId> unsupportedMaterials, in NativeArray<EmbeddedArray32<EntityId>> materialArrays, in NativeArray<EntityId> renderers, ref NativeList<EntityId> unsupportedRenderers) { }

	}


	public static void ClassifyMaterials(in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, in NativeArray<EntityId> allChangedMaterials, in NativeArray<EntityId> allDestroyedMaterials, out NativeList<EntityId> supportedChangedMaterials, out NativeList<EntityId> unsupportedChangedMaterials, out NativeList<EntityId> destroyedMaterials, out NativeList<GPUDrivenMaterialData> supportedChangedMaterialDatas, Allocator allocator) { }

	internal static void ClassifyMaterials$BurstManaged(in NativeParallelHashMap<EntityId, GPUDrivenMaterial> materialMap, in NativeArray<EntityId> allChangedMaterials, in NativeArray<EntityId> allDestroyedMaterials, out NativeList<EntityId> supportedChangedMaterials, out NativeList<EntityId> unsupportedChangedMaterials, out NativeList<EntityId> destroyedMaterials, out NativeList<GPUDrivenMaterialData> supportedChangedMaterialDatas, Allocator allocator) { }

	public static void FindOnlyUsedMeshes(in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeArray<EntityId> changedMeshes, Allocator allocator, out NativeList<EntityId> usedMeshes) { }

	internal static void FindOnlyUsedMeshes$BurstManaged(in NativeParallelHashMap<EntityId, MeshInfo> meshMap, in NativeArray<EntityId> changedMeshes, Allocator allocator, out NativeList<EntityId> usedMeshes) { }

	public static void FindUnsupportedRenderers(in NativeArray<EntityId> unsupportedMaterials, in NativeArray<EmbeddedArray32<EntityId>> materialArrays, in NativeArray<EntityId> renderers, ref NativeList<EntityId> unsupportedRenderers) { }

	internal static void FindUnsupportedRenderers$BurstManaged(in NativeArray<EntityId> unsupportedMaterials, in NativeArray<EmbeddedArray32<EntityId>> materialArrays, in NativeArray<EntityId> renderers, ref NativeList<EntityId> unsupportedRenderers) { }

}

