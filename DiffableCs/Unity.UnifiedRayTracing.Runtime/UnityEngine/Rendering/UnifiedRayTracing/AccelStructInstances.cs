namespace UnityEngine.Rendering.UnifiedRayTracing;

internal sealed class AccelStructInstances : PlayFabRequestEvent<DeleteFilesRequest>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Converter<IdsOfInstances, int> <>9__26_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <GetInstanceIDs>b__26_0(IdsOfInstances item) { }

	}

	public class InstanceEntry
	{
		public GeometryPoolHandle geometryPoolHandle; //Field offset: 0x10
		public Allocation indexInInstanceBuffer; //Field offset: 0x14
		public uint instanceMask; //Field offset: 0x20
		public uint vertexOffset; //Field offset: 0x24
		public uint indexOffset; //Field offset: 0x28

		public InstanceEntry() { }

	}

	public struct RTInstance
	{
		public float4x3 localToWorld; //Field offset: 0x0
		public float localToWorldDeterminant; //Field offset: 0x30
		public float localToWorldDetSign; //Field offset: 0x34
		public uint padding0; //Field offset: 0x38
		public uint padding1; //Field offset: 0x3C
		public float4x3 previousLocalToWorld; //Field offset: 0x40
		public float4x3 localToWorldNormals; //Field offset: 0x70
		public uint renderingLayerMask; //Field offset: 0xA0
		public uint instanceMask; //Field offset: 0xA4
		public uint userMaterialID; //Field offset: 0xA8
		public uint geometryIndex; //Field offset: 0xAC

	}

	private readonly GeometryPool m_GeometryPool; //Field offset: 0x10
	private readonly PersistentGpuArray<RTInstance> m_InstanceBuffer; //Field offset: 0x18
	private readonly Dictionary<int, InstanceEntry> m_Instances; //Field offset: 0x20
	private uint m_FrameTimestamp; //Field offset: 0x28
	private uint m_TransformTouchedLastTimestamp; //Field offset: 0x2C

	public GeometryPool geometryPool
	{
		 get { } //Length: 8
	}

	public GraphicsBuffer indexBuffer
	{
		 get { } //Length: 24
	}

	public PersistentGpuArray<RTInstance> instanceBuffer
	{
		 get { } //Length: 8
	}

	public bool instanceListValid
	{
		 get { } //Length: 16
	}

	public IReadOnlyCollection<InstanceEntry> instances
	{
		 get { } //Length: 80
	}

	public GraphicsBuffer vertexBuffer
	{
		 get { } //Length: 24
	}

	internal AccelStructInstances(GeometryPool geometryPool) { }

	public int AddInstance(MeshInstanceDesc meshInstance, uint materialID, uint renderingLayerMask) { }

	private void AddInstance(Allocation slotAllocation, in MeshInstanceDesc meshInstance, uint materialID, uint renderingLayerMask) { }

	public int AddInstances(Span<MeshInstanceDesc> meshInstances, Span<uint> materialIDs, Span<uint> renderingLayerMask) { }

	public void Bind(CommandBuffer cmd, IRayTracingShader shader) { }

	public void ClearInstances() { }

	public void Dispose() { }

	public GeometryPool get_geometryPool() { }

	public GraphicsBuffer get_indexBuffer() { }

	public PersistentGpuArray<RTInstance> get_instanceBuffer() { }

	public bool get_instanceListValid() { }

	public IReadOnlyCollection<InstanceEntry> get_instances() { }

	public GraphicsBuffer get_vertexBuffer() { }

	public MeshChunk GetEntryGeomAllocation(GeometryPoolHandle handle, int submeshIndex) { }

	public int GetInstanceCount() { }

	public void NextFrame() { }

	private static float4x3 NormalMatrix(float4x4 m) { }

	public void RemoveInstance(int instanceHandle) { }

	private static float4x3 ToFloat4x3(in float4x4 m) { }

	public void UpdateInstanceMask(int instanceHandle, uint mask) { }

	public void UpdateInstanceMaterialID(int instanceHandle, uint materialID) { }

	public void UpdateInstanceTransform(int instanceHandle, Matrix4x4 localToWorldMatrix) { }

	public void UpdateRenderingLayerMask(int instanceHandle, uint renderingLayerMask) { }

}

