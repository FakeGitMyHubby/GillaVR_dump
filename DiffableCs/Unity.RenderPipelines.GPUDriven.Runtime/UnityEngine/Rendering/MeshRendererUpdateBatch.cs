namespace UnityEngine.Rendering;

internal struct MeshRendererUpdateBatch : T
{
	internal static class DidGPUArchetypeChange_0000032C$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static bool Invoke(in NativeReference<GPUArchetypeManager> archetypeManager, in DefaultGPUComponents defaultGPUComponents, in NativeArray<InstanceHandle> instances, MeshRendererUpdateBatch* updateBatch, ref RenderWorld renderWorld, in GPUComponentSet overrideComponentSet) { }

	}

	public enum LightmapUsage : int
	{
		Unknown = null,
		All = null,
		None = null,
	}

	public JaggedSpan<EntityId> instanceIDs; //Field offset: 0x0
	public JaggedSpan<float4x4> localToWorlds; //Field offset: 0x20
	public JaggedSpan<float4x4> prevLocalToWorlds; //Field offset: 0x40
	public JaggedSpan<EntityId> meshIDs; //Field offset: 0x60
	public JaggedSpan<EntityId> materialIDs; //Field offset: 0x80
	public JaggedSpan<RangeInt> subMaterialRanges; //Field offset: 0xA0
	public JaggedSpan<ushort> subMeshStartIndices; //Field offset: 0xC0
	public JaggedSpan<AABB> localBounds; //Field offset: 0xE0
	public JaggedSpan<InternalMeshRendererSettings> rendererSettings; //Field offset: 0x100
	public JaggedSpan<EntityId> parentLODGroupIDs; //Field offset: 0x120
	public JaggedSpan<byte> lodMasks; //Field offset: 0x140
	public JaggedSpan<InternalMeshLodRendererSettings> meshLodSettings; //Field offset: 0x160
	public JaggedSpan<short> lightmapIndices; //Field offset: 0x180
	public JaggedSpan<int> rendererPriorities; //Field offset: 0x1A0
	public JaggedSpan<ulong> sceneCullingMasks; //Field offset: 0x1C0
	public NativeList<ulong> sharedSceneCullingMasks; //Field offset: 0x1E0
	public NativeArray<GPUComponentJaggedUpdate> gpuComponentUpdates; //Field offset: 0x1E8
	public JaggedBitSpan renderingEnabled; //Field offset: 0x1F8
	public MeshRendererComponentMask componentMask; //Field offset: 0x218
	public MeshRendererUpdateType updateType; //Field offset: 0x21C
	public LightmapUsage lightmapUsage; //Field offset: 0x220
	public BlendProbesUsage blendProbesUsage; //Field offset: 0x224
	public bool useSharedSceneCullingMask; //Field offset: 0x228
	internal bool mightIncludeTrees; //Field offset: 0x229

	public int SectionCount
	{
		 get { } //Length: 72
	}

	public int TotalLength
	{
		 get { } //Length: 60
	}

	public MeshRendererUpdateBatch(MeshRendererComponentMask componentMask, NativeArray<GPUComponent> gpuComponents, MeshRendererUpdateType updateType, LightmapUsage lightmapUsage, BlendProbesUsage blendProbesUsage, bool useSharedSceneCullingMask, int initialCapacity, Allocator allocator) { }

	public void AddSection(in MeshRendererUpdateSection section) { }

	private bool DeepValidateImpl() { }

	public void Dispose() { }

	public int get_SectionCount() { }

	public int get_TotalLength() { }

	public NativeArray<short> GetLightmapIndexSectionOrDefault(int index) { }

	public NativeArray<AABB> GetLocalBoundsSectionOrDefault(int index) { }

	public NativeArray<float4x4> GetLocalToWorldSectionOrDefault(int index) { }

	public NativeArray<byte> GetLODMaskSectionOrDefault(int index) { }

	public NativeArray<EntityId> GetMaterialSectionOrDefault(int index) { }

	public NativeArray<InternalMeshLodRendererSettings> GetMeshLodSettingsSectionOrDefault(int index) { }

	public NativeArray<EntityId> GetMeshSectionOrDefault(int index) { }

	public NativeArray<EntityId> GetParentLODGroupIDSectionOrDefault(int index) { }

	public NativeArray<int> GetRendererPrioritySectionOrDefault(int index) { }

	public NativeArray<InternalMeshRendererSettings> GetRendererSettingsSectionOrDefault(int index) { }

	public UnsafeBitArray GetRenderingEnabledSectionOrDefault(int index) { }

	public int GetSectionLength(int sectionIndex) { }

	public NativeArray<RangeInt> GetSubMaterialRangeSectionOrDefault(int index) { }

	public NativeArray<ushort> GetSubMeshStartIndexSectionOrDefault(int index) { }

	public bool HasAnyComponent(MeshRendererComponentMask bits) { }

	private bool HasSameLayout(in GPUComponentJaggedUpdate update, in JaggedSpan<EntityId> instanceIDs) { }

	internal void Validate() { }

	private bool ValidateEmptyOrSameLayout(MeshRendererComponentMask component, JaggedSpan<T> components, JaggedSpan<EntityId> instanceIDs) { }

	private bool ValidateEmptyOrSameSectionCount(MeshRendererComponentMask component, JaggedSpan<T> components, JaggedSpan<EntityId> instanceIDs) { }

	private bool ValidateGPUComponentUpdates(in GPUComponentJaggedUpdate update, JaggedSpan<EntityId> instanceIDs) { }

	private void ValidateImpl() { }

	private bool ValidateNoDuplicatePropertyID(in NativeArray<GPUComponentJaggedUpdate> updates) { }

	private bool ValidateSceneCullingMask(JaggedSpan<ulong> sceneCullingMasks, NativeList<ulong> sharedSceneCullingMasks, bool useSharedSceneCullingMask, JaggedSpan<EntityId> instanceIDs) { }

}

