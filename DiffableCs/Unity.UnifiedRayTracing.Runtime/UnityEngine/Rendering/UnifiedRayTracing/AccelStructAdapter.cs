namespace UnityEngine.Rendering.UnifiedRayTracing;

internal sealed class AccelStructAdapter : IEnumerator<Touch>
{
	private struct IdsOfInstances
	{
		public int IdOfInstance; //Field offset: 0x0
		public int AccelStructID; //Field offset: 0x4

	}

	private struct ScratchBufferLayout
	{
		public uint LeafParents; //Field offset: 0x0
		public uint TreeletCount; //Field offset: 0x4
		public uint TreeletRoots; //Field offset: 0x8
		public uint PrimitiveCounts; //Field offset: 0xC
		public uint TotalSize; //Field offset: 0x10

		public static ScratchBufferLayout Create(uint triangleCount) { }

		private uint Reserve(uint size) { }

	}

	private IRayTracingAccelStruct _accelStruct; //Field offset: 0x10
	private AccelStructInstances _instances; //Field offset: 0x18
	private readonly Dictionary<ulong, IdsOfInstances[]> _objectHandleToInstances; //Field offset: 0x20

	public GeometryPool GeometryPool
	{
		 get { } //Length: 24
	}

	internal AccelStructInstances Instances
	{
		 get { } //Length: 8
	}

	public AccelStructAdapter(IRayTracingAccelStruct accelStruct, GeometryPool geometryPool) { }

	public AccelStructAdapter(IRayTracingAccelStruct accelStruct, RayTracingResources resources) { }

	private void AddHeightmap(TerrainDesc terrainDesc, ref List<IdsOfInstances> instanceHandles) { }

	public void AddInstance(ulong objectHandle, Component meshRendererOrTerrain, Span<uint> perSubMeshMask, Span<uint> perSubMeshMaterialIDs, Span<bool> perSubMeshIsOpaque, uint renderingLayerMask) { }

	public void AddInstance(ulong objectHandle, Mesh mesh, Matrix4x4 localToWorldMatrix, Span<uint> perSubMeshMask, Span<uint> perSubMeshMaterialIDs, Span<bool> perSubMeshIsOpaque, uint renderingLayerMask) { }

	private void AddInstance(ulong objectHandle, TerrainDesc terrainDesc) { }

	private IdsOfInstances AddInstance(MeshInstanceDesc instanceDesc, uint materialID, uint renderingLayerMask) { }

	private void AddTrees(TerrainDesc terrainDesc, ref List<IdsOfInstances> instanceHandles) { }

	public void Bind(CommandBuffer cmd, string propertyName, IRayTracingShader shader) { }

	public void Build(CommandBuffer cmd, ref GraphicsBuffer scratchBuffer) { }

	public void Dispose() { }

	public GeometryPool get_GeometryPool() { }

	internal AccelStructInstances get_Instances() { }

	public IRayTracingAccelStruct GetAccelerationStructure() { }

	public bool GetInstanceIDs(ulong rendererID, out int[] instanceIDs) { }

	public void NextFrame() { }

	public void RemoveInstance(ulong objectHandle) { }

	public void UpdateInstanceMask(ulong objectHandle, Span<uint> perSubMeshMask) { }

	public void UpdateInstanceMask(ulong objectHandle, uint mask) { }

	public void UpdateInstanceMaterialIDs(ulong objectHandle, Span<uint> perSubMeshMaterialIDs) { }

	public void UpdateInstanceTransform(ulong objectHandle, Matrix4x4 localToWorldMatrix) { }

}

