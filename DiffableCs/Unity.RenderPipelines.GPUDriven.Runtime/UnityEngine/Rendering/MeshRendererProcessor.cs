namespace UnityEngine.Rendering;

internal class MeshRendererProcessor : List<SlotUsageEntry>
{
	public struct GPUComponentUploadSource
	{
		public JaggedSpan<byte> data; //Field offset: 0x0
		public GPUComponentHandle component; //Field offset: 0x20
		public int componentSize; //Field offset: 0x24

	}

	public enum Version : int
	{
		Initial = null,
		Count = null,
		Latest = null,
	}

	private GPUDrivenProcessor m_GPUDrivenProcessor; //Field offset: 0x10
	private InstanceCullingBatcher m_CullingBatcher; //Field offset: 0x18
	private NativeReference<GPUArchetypeManager> m_ArchetypeManager; //Field offset: 0x20
	private InstanceDataSystem m_InstanceDataSystem; //Field offset: 0x30
	private LODGroupDataSystem m_LODGroupDataSystem; //Field offset: 0x38
	private GPUDrivenRendererDataCallback m_ProcessGameObjectUpdateBatchCallback; //Field offset: 0x40
	private NativeArray<uint> m_CPUUploadBuffer; //Field offset: 0x48
	private GraphicsBuffer m_GPUUploadBuffer; //Field offset: 0x58

	public MeshRendererProcessor(GPUDrivenProcessor gpuDrivenProcessor, GPUResidentContext grdContext) { }

	private bool AnyInstanceUseBlendProbes(NativeArray<InstanceHandle> instances) { }

	private NativeArray<GPUComponentUploadSource> BuildGPUComponentOverrideUploadSources(in MeshRendererUpdateBatch updateBatch, Allocator allocator, out GPUComponentSet overrideComponentSet) { }

	internal static GPUComponentSet ComputeComponentSet(in DefaultGPUComponents defaultGPUComponents, bool useLightmaps, bool blendProbes, bool hasTree) { }

	internal static GPUComponentSet ComputeComponentSet(in DefaultGPUComponents defaultGPUComponents, InternalMeshRendererSettings rendererSettings, int lightmapIndex) { }

	internal static GPUComponentSet ComputeComponentSet(in DefaultGPUComponents defaultGPUComponents, LightmapUsage lightmapUsage, BlendProbesUsage blendProbesUsage) { }

	private NativeArray<GPUArchetypeHandle> ComputeInstanceGPUArchetypes(ref MeshRendererUpdateBatch updateBatch, GPUComponentSet overrideComponentSet, Allocator allocator) { }

	public void DestroyInstances(NativeArray<EntityId> destroyedRenderers) { }

	private bool DidGPUArchetypesChange(NativeArray<InstanceHandle> instances, in MeshRendererUpdateBatch updateBatch, GPUComponentSet overrideComponentSet) { }

	public void Dispose() { }

	private void EnsureUploadBufferUintCount(int uintCount) { }

	private ValueTuple<NativeList<EntityId>, NativeList<EntityId>> FindRenderersFromMaterialsOrMeshes(NativeArray<EntityId> sortedExcludeRenderers, NativeHashSet<EntityId> materials, NativeHashSet<EntityId> meshes, Allocator rendererListAllocator) { }

	public void ProcessGameObjectChanges(NativeArray<EntityId> changedRenderers) { }

	public void ProcessGameObjectTransformChanges(in TransformDispatchData transformChanges) { }

	private void ProcessGameObjectUpdateBatch(in GPUDrivenMeshRendererData rendererData) { }

	public void ProcessRendererMaterialAndMeshChanges(NativeArray<EntityId> excludedRenderers, NativeArray<EntityId> changedMaterials, NativeArray<GPUDrivenMaterialData> changedMaterialDatas, NativeArray<EntityId> changedMeshes) { }

	public void ProcessUpdateBatch(ref MeshRendererUpdateBatch updateBatch) { }

	private void UploadGPUComponentOverrides(GPUComponentSet componentSet, NativeArray<GPUComponentUploadSource> uploadSources, NativeArray<InstanceHandle> instances) { }

	private void ValidateGPUArchetypesDidNotChange(NativeArray<InstanceHandle> instances, in MeshRendererUpdateBatch updateBatch, GPUComponentSet overrideComponentSet) { }

	private void ValidateNoInstanceUsesBlendProbes(NativeArray<InstanceHandle> instances) { }

}

