namespace UnityEngine.Rendering.UnifiedRayTracing;

internal class ComputeRayTracingAccelStruct : IEnumerator<UxmlAsset>, T
{
	public struct Allocation
	{
		public static readonly Allocation Invalid; //Field offset: 0x0
		public int handle; //Field offset: 0x0
		public Block block; //Field offset: 0x4

		public bool valid
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		private static Allocation() { }

		[IsReadOnly]
		public bool get_valid() { }

	}

	private sealed class RadeonRaysInstance
	{
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"mesh", "subMeshIndex"})]
		public ValueTuple<int, int> geomKey; //Field offset: 0x10
		public MeshBlas blas; //Field offset: 0x18
		public uint instanceMask; //Field offset: 0x20
		public bool triangleCullingEnabled; //Field offset: 0x24
		public bool invertTriangleCulling; //Field offset: 0x25
		public uint userInstanceID; //Field offset: 0x28
		public bool opaqueGeometry; //Field offset: 0x2C
		public Transform localToWorldTransform; //Field offset: 0x30

		public RadeonRaysInstance() { }

	}

	private struct Triangle
	{
		public float3 v0; //Field offset: 0x0
		public float3 v1; //Field offset: 0xC
		public float3 v2; //Field offset: 0x18

	}

	private readonly uint m_HandleObfuscation; //Field offset: 0x10
	private readonly RadeonRaysAPI m_RadeonRaysAPI; //Field offset: 0x18
	private readonly BuildFlags m_BuildFlags; //Field offset: 0x20
	private readonly ReferenceCounter m_Counter; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"mesh", "subMeshIndex"})]
	private readonly Dictionary<ValueTuple<int, int>, MeshBlas> m_Blases; //Field offset: 0x30
	internal BlockAllocator m_BlasAllocator; //Field offset: 0x38
	private GraphicsBuffer m_BlasBuffer; //Field offset: 0x58
	internal BlockAllocator m_BlasLeavesAllocator; //Field offset: 0x60
	private GraphicsBuffer m_BlasLeavesBuffer; //Field offset: 0x80
	private readonly BLASPositionsPool m_BlasPositions; //Field offset: 0x88
	private Nullable<TopLevelAccelStruct> m_TopLevelAccelStruct; //Field offset: 0x90
	private readonly ComputeShader m_CopyShader; //Field offset: 0xB8
	private readonly Dictionary<int, RadeonRaysInstance> m_RadeonInstances; //Field offset: 0xC0
	private readonly Queue<uint> m_FreeHandles; //Field offset: 0xC8

	internal GraphicsBuffer bottomLevelBvhBuffer
	{
		 get { } //Length: 88
	}

	internal GraphicsBuffer instanceInfoBuffer
	{
		 get { } //Length: 88
	}

	internal GraphicsBuffer topLevelBvhBuffer
	{
		 get { } //Length: 88
	}

	internal ComputeRayTracingAccelStruct(AccelerationStructureOptions options, RayTracingResources resources, ReferenceCounter counter, int blasBufferInitialSizeBytes = null) { }

	public int AddInstance(MeshInstanceDesc meshInstance) { }

	private void AllocateBlas(Mesh mesh, int submeshIndex, MeshBlas blas) { }

	private Allocation AllocateBlasInternalNodes(int allocationNodeCount) { }

	private Allocation AllocateBlasLeafNodes(int allocationNodeCount) { }

	public void Bind(CommandBuffer cmd, string name, ComputeShader shader, int kernelIndex) { }

	public void Bind(CommandBuffer cmd, string name, IRayTracingShader shader) { }

	public void Build(CommandBuffer cmd, GraphicsBuffer scratchBuffer) { }

	private void BuildMissingBottomLevelAccelStructs(CommandBuffer cmd, GraphicsBuffer scratchBuffer) { }

	private void BuildTopLevelAccelStruct(CommandBuffer cmd, GraphicsBuffer scratchBuffer) { }

	[Conditional("UNITY_ASSERTIONS")]
	private void CheckInstanceHandleIsValid(int instanceHandle) { }

	public void ClearInstances() { }

	private BuildFlags ConvertFlagsToGpuBuild(BuildFlags flags) { }

	private static Matrix4x4 ConvertTranform(Transform input) { }

	private static Transform ConvertTranform(Matrix4x4 input) { }

	private void CreateBvh(CommandBuffer cmd, GraphicsBuffer scratchBuffer) { }

	private void DeleteMeshBlas(ValueTuple<int, int> geomKey, MeshBlas blas) { }

	public void Dispose() { }

	private void FreeTopLevelAccelStruct() { }

	internal GraphicsBuffer get_bottomLevelBvhBuffer() { }

	internal GraphicsBuffer get_instanceInfoBuffer() { }

	internal GraphicsBuffer get_topLevelBvhBuffer() { }

	public ulong GetBuildScratchBufferRequiredSizeInBytes() { }

	private ulong GetBvhBuildScratchBufferSizeInDwords() { }

	private static int3 GetFaceIndices(List<int> indices, int triangleIdx) { }

	private MeshBlas GetOrAllocateMeshBlas(Mesh mesh, int subMeshIndex) { }

	private static Triangle GetTriangle(List<Vector3> vertices, int3 idx) { }

	private GraphicsBuffer LoadIndexBuffer(Mesh mesh) { }

	private GraphicsBuffer LoadPositionBuffer(Mesh mesh, out int stride, out int offset) { }

	private int NewHandle() { }

	private void ReleaseHandle(int handle) { }

	public void RemoveInstance(int instanceHandle) { }

	public void UpdateInstanceID(int instanceHandle, uint instanceID) { }

	public void UpdateInstanceMask(int instanceHandle, uint mask) { }

	public void UpdateInstanceTransform(int instanceHandle, Matrix4x4 localToWorldMatrix) { }

}

