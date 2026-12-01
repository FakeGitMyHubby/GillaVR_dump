namespace UnityEngine.Rendering.UnifiedRayTracing;

public sealed class RayTracingContext : PlayFabRequestEvent<DeleteLeaderboardEntriesRequest>
{
	private RayTracingResources <Resources>k__BackingField; //Field offset: 0x10
	private RayTracingBackend <BackendType>k__BackingField; //Field offset: 0x18
	private readonly IRayTracingBackend m_Backend; //Field offset: 0x20
	private readonly ReferenceCounter m_AccelStructCounter; //Field offset: 0x28
	private readonly GraphicsBuffer m_DispatchBuffer; //Field offset: 0x30

	public RayTracingBackend BackendType
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public RayTracingResources Resources
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public RayTracingContext(RayTracingBackend backend, RayTracingResources resources) { }

	public RayTracingContext(RayTracingResources resources) { }

	public IRayTracingAccelStruct CreateAccelerationStructure(AccelerationStructureOptions options) { }

	public IRayTracingShader CreateRayTracingShader(Object shader) { }

	public void Dispose() { }

	public RayTracingBackend get_BackendType() { }

	public RayTracingResources get_Resources() { }

	public ulong GetRequiredTraceScratchBufferSizeInBytes(uint width, uint height, uint depth) { }

	public static uint GetScratchBufferStrideInBytes() { }

	public static bool IsBackendSupported(RayTracingBackend backend) { }

	public IRayTracingShader LoadRayTracingShaderFromAssetBundle(AssetBundle assetBundle, string name) { }

	private void set_BackendType(RayTracingBackend value) { }

	private void set_Resources(RayTracingResources value) { }

}

