namespace UnityEngine.Rendering.UnifiedRayTracing;

public sealed class RayTracingContext : T
{
	[CompilerGenerated]
	private RayTracingResources <Resources>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RayTracingBackend <BackendType>k__BackingField; //Field offset: 0x18
	private readonly IRayTracingBackend m_Backend; //Field offset: 0x20
	private readonly ReferenceCounter m_AccelStructCounter; //Field offset: 0x28
	private readonly GraphicsBuffer m_DispatchBuffer; //Field offset: 0x30

	public RayTracingBackend BackendType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public RayTracingResources Resources
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public RayTracingContext(RayTracingBackend backend, RayTracingResources resources) { }

	public RayTracingContext(RayTracingResources resources) { }

	public IRayTracingAccelStruct CreateAccelerationStructure(AccelerationStructureOptions options) { }

	public IRayTracingShader CreateRayTracingShader(Object shader) { }

	public void Dispose() { }

	[CompilerGenerated]
	public RayTracingBackend get_BackendType() { }

	[CompilerGenerated]
	public RayTracingResources get_Resources() { }

	public ulong GetRequiredTraceScratchBufferSizeInBytes(uint width, uint height, uint depth) { }

	public static uint GetScratchBufferStrideInBytes() { }

	public static bool IsBackendSupported(RayTracingBackend backend) { }

	public IRayTracingShader LoadRayTracingShaderFromAssetBundle(AssetBundle assetBundle, string name) { }

	[CompilerGenerated]
	private void set_BackendType(RayTracingBackend value) { }

	[CompilerGenerated]
	private void set_Resources(RayTracingResources value) { }

}

