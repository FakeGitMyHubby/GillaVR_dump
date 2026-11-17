namespace UnityEngine.Rendering;

[MovedFrom("UnityEngine.Experimental.Rendering")]
public struct RayTracingMeshInstanceConfig
{
	public Mesh mesh; //Field offset: 0x0
	public uint subMeshIndex; //Field offset: 0x8
	public RayTracingSubMeshFlags subMeshFlags; //Field offset: 0xC
	[CompilerGenerated]
	private RayTracingMode <rayTracingMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <dynamicGeometry>k__BackingField; //Field offset: 0x14
	public Material material; //Field offset: 0x18
	public MaterialPropertyBlock materialProperties; //Field offset: 0x20
	public bool enableTriangleCulling; //Field offset: 0x28
	public bool frontTriangleCounterClockwise; //Field offset: 0x29
	public int layer; //Field offset: 0x2C
	public uint renderingLayerMask; //Field offset: 0x30
	public uint mask; //Field offset: 0x34
	public MotionVectorGenerationMode motionVectorMode; //Field offset: 0x38
	public LightProbeUsage lightProbeUsage; //Field offset: 0x3C
	[Obsolete("This field is obsolete. #from(6000.5)", False)]
	public LightProbeProxyVolume lightProbeProxyVolume; //Field offset: 0x40
	[CompilerGenerated]
	private RayTracingAccelerationStructureBuildFlags <accelerationStructureBuildFlags>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <accelerationStructureBuildFlagsOverride>k__BackingField; //Field offset: 0x4C
	public int meshLod; //Field offset: 0x50

	public RayTracingAccelerationStructureBuildFlags accelerationStructureBuildFlags
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool accelerationStructureBuildFlagsOverride
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Obsolete("dynamicGeometry has been deprecated and will be removed in the future. Use rayTracingMode instead.", False)]
	public bool dynamicGeometry
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public RayTracingMode rayTracingMode
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public RayTracingMeshInstanceConfig() { }

	public RayTracingMeshInstanceConfig(Mesh mesh, uint subMeshIndex, Material material) { }

	[CompilerGenerated]
	public void set_accelerationStructureBuildFlags(RayTracingAccelerationStructureBuildFlags value) { }

	[CompilerGenerated]
	public void set_accelerationStructureBuildFlagsOverride(bool value) { }

	[CompilerGenerated]
	public void set_dynamicGeometry(bool value) { }

	[CompilerGenerated]
	public void set_rayTracingMode(RayTracingMode value) { }

}

