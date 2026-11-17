namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Math/Matrix4x4.h")]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[RequiredByNativeCode]
public class BatchRendererGroup : T
{
	[Flags]
	public enum LightmapMixedBakeModes : int
	{
		None = null,
		IndirectOnly = null,
		Subtractive = null,
		Shadowmask = null,
	}

	public delegate OnFinishedCulling
	{

		public OnFinishedCulling(object object, nint method) { }

		public virtual void Invoke(nint customCullingResult) { }

	}

	public delegate OnPerformCulling
	{

		public OnPerformCulling(object object, nint method) { }

		public virtual JobHandle Invoke(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext, BatchCullingOutput cullingOutput, nint userContext) { }

	}

	private nint m_GroupHandle; //Field offset: 0x10
	private OnPerformCulling m_PerformCulling; //Field offset: 0x18
	private OnFinishedCulling m_FinishedCulling; //Field offset: 0x20

	public static BatchBufferTarget BufferTarget
	{
		 get { } //Length: 40
	}

	internal nint Handle
	{
		 get { } //Length: 8
	}

	public BatchRendererGroup(BatchRendererGroupCreateInfo info) { }

	public BatchID AddBatch(NativeArray<MetadataValue> batchMetadata, GraphicsBufferHandle buffer) { }

	private BatchID AddDrawCommandBatch(nint values, int count, GraphicsBufferHandle buffer, uint bufferOffset, uint windowSize) { }

	private static void AddDrawCommandBatch_Injected(nint _unity_self, nint values, int count, in GraphicsBufferHandle buffer, uint bufferOffset, uint windowSize, out BatchID ret) { }

	private static nint Create(BatchRendererGroup group, void* userContext) { }

	private static void Destroy(nint groupHandle) { }

	public void Dispose() { }

	public static BatchBufferTarget get_BufferTarget() { }

	internal nint get_Handle() { }

	private static BatchBufferTarget GetBufferTarget() { }

	[RequiredByNativeCode]
	private static void InvokeOnFinishedCulling(BatchRendererGroup group, nint customCullingResult) { }

	[RequiredByNativeCode]
	private static void InvokeOnPerformCulling(BatchRendererGroup group, ref BatchRendererCullingOutput context, ref LODParameters lodParameters, nint userContext) { }

	[FreeFunction("BatchRendererGroup::OcclusionTestAABB", IsThreadSafe = True)]
	internal static bool OcclusionTestAABB(nint occlusionBuffer, Bounds aabb) { }

	private static bool OcclusionTestAABB_Injected(nint occlusionBuffer, in Bounds aabb) { }

	public void RemoveBatch(BatchID batchID) { }

	private void RemoveDrawCommandBatch(BatchID batchID) { }

	private static void RemoveDrawCommandBatch_Injected(nint _unity_self, in BatchID batchID) { }

	public void UnregisterMaterial(BatchMaterialID material) { }

	private static void UnregisterMaterial_Injected(nint _unity_self, in BatchMaterialID material) { }

	public void UnregisterMesh(BatchMeshID mesh) { }

	private static void UnregisterMesh_Injected(nint _unity_self, in BatchMeshID mesh) { }

}

