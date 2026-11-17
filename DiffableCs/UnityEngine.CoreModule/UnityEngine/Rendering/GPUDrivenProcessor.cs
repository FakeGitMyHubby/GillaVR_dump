namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Camera/GPUDrivenProcessor.h")]
[RequiredByNativeCode]
internal class GPUDrivenProcessor
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_ScreenRelativeTransitionHeights>e__FixedBuffer
	{
		public ushort FixedElementField; //Field offset: 0x0

	}

	internal nint m_Ptr; //Field offset: 0x10

	public bool enablePartialRendering
	{
		 set { } //Length: 88
	}

	public GPUDrivenProcessor() { }

	[FreeFunction("GPUDrivenProcessor::ClassifyMaterials")]
	public static int ClassifyMaterials(ReadOnlySpan<EntityId> materialIDs, Span<EntityId> unsupportedMaterialIDs, Span<EntityId> supportedMaterialIDs, Span<GPUDrivenMaterialData> supportedPackedMaterialDatas) { }

	private static int ClassifyMaterials_Injected(ref ManagedSpanWrapper materialIDs, ref ManagedSpanWrapper unsupportedMaterialIDs, ref ManagedSpanWrapper supportedMaterialIDs, ref ManagedSpanWrapper supportedPackedMaterialDatas) { }

	private void Destroy() { }

	public void DisableGPUDrivenRendering(ReadOnlySpan<EntityId> renderers) { }

	private static void DisableGPUDrivenRendering_Injected(nint _unity_self, ref ManagedSpanWrapper renderers) { }

	public void DispatchLODGroupData(ReadOnlySpan<EntityId> lodGroups, bool transformOnly, GPUDrivenLODGroupDataCallback callback) { }

	private static void DispatchLODGroupData_Injected(nint _unity_self, ref ManagedSpanWrapper lodGroups, bool transformOnly, GPUDrivenLODGroupDataCallback callback) { }

	public void Dispose() { }

	public void EnableGPUDrivenRenderingAndDispatchRendererData(ReadOnlySpan<EntityId> renderers, GPUDrivenRendererDataCallback callback) { }

	private static void EnableGPUDrivenRenderingAndDispatchRendererData_Injected(nint _unity_self, ref ManagedSpanWrapper renderers, GPUDrivenRendererDataCallback callback) { }

	[FreeFunction("GPUDrivenProcessor::FetchMeshDatas")]
	public static void FetchMeshDatas(ReadOnlySpan<EntityId> meshIDs, GPUDrivenFetchMeshesDataCallback callback) { }

	private static void FetchMeshDatas_Injected(ref ManagedSpanWrapper meshIDs, GPUDrivenFetchMeshesDataCallback callback) { }

	protected override void Finalize() { }

	private static nint Internal_Create() { }

	private static void Internal_Destroy(nint ptr) { }

	[FreeFunction("GPUDrivenProcessor::RegisterMaterials", IsThreadSafe = True)]
	private static void RegisterMaterials(nint brg, ReadOnlySpan<EntityId> materials, Span<GPUDrivenMaterial> materialDatas) { }

	public static void RegisterMaterials(BatchRendererGroup brg, NativeArray<EntityId> materials, NativeArray<GPUDrivenMaterial> materialDatas) { }

	private static void RegisterMaterials_Injected(nint brg, ref ManagedSpanWrapper materials, ref ManagedSpanWrapper materialDatas) { }

	[FreeFunction("GPUDrivenProcessor::RegisterMeshes", IsThreadSafe = True)]
	private static void RegisterMeshes(nint brg, ReadOnlySpan<EntityId> meshInstanceIDs, Span<BatchMeshID> batchMeshIDs) { }

	public static void RegisterMeshes(BatchRendererGroup brg, NativeArray<EntityId> meshInstanceIDs, NativeArray<BatchMeshID> batchMeshIDs) { }

	private static void RegisterMeshes_Injected(nint brg, ref ManagedSpanWrapper meshInstanceIDs, ref ManagedSpanWrapper batchMeshIDs) { }

	public void set_enablePartialRendering(bool value) { }

	private static void set_enablePartialRendering_Injected(nint _unity_self, bool value) { }

}

