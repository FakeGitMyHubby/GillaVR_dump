namespace UnityEngine.Rendering.RadeonRays;

internal class RadeonRaysAPI : IEnumerator<Task>
{
	public const Target BufferTarget = null; //Field offset: 0x0
	private readonly HlbvhBuilder buildBvh; //Field offset: 0x10
	private readonly HlbvhTopLevelBuilder buildTopLevelBvh; //Field offset: 0x18
	private readonly RestructureBvh restructureBvh; //Field offset: 0x20

	public RadeonRaysAPI(RadeonRaysShaders shaders) { }

	public void BuildMeshAccelStruct(CommandBuffer cmd, MeshBuildInfo buildInfo, BuildFlags buildFlags, GraphicsBuffer scratchBuffer, in BottomLevelLevelAccelStruct result) { }

	public TopLevelAccelStruct BuildSceneAccelStruct(CommandBuffer cmd, GraphicsBuffer meshAccelStructsBuffer, Instance[] instances, GraphicsBuffer scratchBuffer) { }

	public static int BvhInternalNodeSizeInBytes() { }

	public static int BvhInternalNodeSizeInDwords() { }

	public static int BvhLeafNodeSizeInBytes() { }

	public static int BvhLeafNodeSizeInDwords() { }

	public TopLevelAccelStruct CreateSceneAccelStructBuffers(GraphicsBuffer meshAccelStructsBuffer, uint tlasSizeInDwords, Instance[] instances) { }

	public void Dispose() { }

	public MeshBuildMemoryRequirements GetMeshBuildMemoryRequirements(MeshBuildInfo buildInfo, BuildFlags buildFlags) { }

	public SceneBuildMemoryRequirements GetSceneBuildMemoryRequirements(uint instanceCount) { }

	public SceneMemoryRequirements GetSceneMemoryRequirements(MeshBuildInfo[] buildInfos, BuildFlags buildFlags) { }

	public static ulong GetTraceMemoryRequirements(uint rayCount) { }

}

