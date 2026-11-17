namespace UnityEngine.Rendering;

[MovedFrom("UnityEngine.Experimental.Rendering")]
public sealed class RayTracingAccelerationStructure : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__7_0(Light[] requests, NativeArray<LightDataGI> lightsOutput) { }

	}

	public struct BuildSettings
	{
		[CompilerGenerated]
		private RayTracingAccelerationStructureBuildFlags <buildFlags>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Vector3 <relativeOrigin>k__BackingField; //Field offset: 0x4

		public RayTracingAccelerationStructureBuildFlags buildFlags
		{
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public Vector3 relativeOrigin
		{
			[CompilerGenerated]
			 set { } //Length: 12
		}

		public BuildSettings() { }

		[CompilerGenerated]
		public void set_buildFlags(RayTracingAccelerationStructureBuildFlags value) { }

		[CompilerGenerated]
		public void set_relativeOrigin(Vector3 value) { }

	}

	public enum ManagementMode : int
	{
		Manual = null,
		Automatic = null,
	}

	[Flags]
	public enum RayTracingModeMask : int
	{
		Nothing = null,
		Static = null,
		DynamicTransform = null,
		DynamicGeometry = null,
		DynamicGeometryManualUpdate = null,
		Everything = null,
	}

	public struct Settings
	{
		public ManagementMode managementMode; //Field offset: 0x0
		public RayTracingModeMask rayTracingModeMask; //Field offset: 0x4
		public int layerMask; //Field offset: 0x8
		[CompilerGenerated]
		private RayTracingAccelerationStructureBuildFlags <buildFlagsStaticGeometries>k__BackingField; //Field offset: 0xC
		[CompilerGenerated]
		private RayTracingAccelerationStructureBuildFlags <buildFlagsDynamicGeometries>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private bool <enableCompaction>k__BackingField; //Field offset: 0x14

		public RayTracingAccelerationStructureBuildFlags buildFlagsDynamicGeometries
		{
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public RayTracingAccelerationStructureBuildFlags buildFlagsStaticGeometries
		{
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public bool enableCompaction
		{
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public Settings() { }

		[CompilerGenerated]
		public void set_buildFlagsDynamicGeometries(RayTracingAccelerationStructureBuildFlags value) { }

		[CompilerGenerated]
		public void set_buildFlagsStaticGeometries(RayTracingAccelerationStructureBuildFlags value) { }

		[CompilerGenerated]
		public void set_enableCompaction(bool value) { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	public RayTracingAccelerationStructure(Settings settings) { }

	public int AddInstance(in RayTracingMeshInstanceConfig config, Matrix4x4 matrix, Nullable<Matrix4x4> prevMatrix = null, uint id = null) { }

	[FreeFunction("RayTracingAccelerationStructure_Bindings::AddMeshInstance", HasExplicitThis = True)]
	private int AddMeshInstance(RayTracingMeshInstanceConfig config, Matrix4x4 matrix, Matrix4x4* prevMatrix, uint id = null) { }

	private static int AddMeshInstance_Injected(nint _unity_self, in RayTracingMeshInstanceConfig config, in Matrix4x4 matrix, Matrix4x4* prevMatrix, uint id) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::ClearInstances", HasExplicitThis = True)]
	public void ClearInstances() { }

	private static void ClearInstances_Injected(nint _unity_self) { }

	[FreeFunction("RayTracingAccelerationStructure_Bindings::Create")]
	private static nint Create(Settings desc) { }

	private static nint Create_Injected(in Settings desc) { }

	[FreeFunction("RayTracingAccelerationStructure_Bindings::Destroy")]
	private static void Destroy(RayTracingAccelerationStructure accelStruct) { }

	private static void Destroy_Injected(nint accelStruct) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public void RemoveInstance(int handle) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::RemoveInstance", HasExplicitThis = True)]
	private void RemoveInstance_InstanceID(int instanceID) { }

	private static void RemoveInstance_InstanceID_Injected(nint _unity_self, int instanceID) { }

	public void UpdateInstanceID(int handle, uint instanceID) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::UpdateInstanceID", HasExplicitThis = True)]
	private void UpdateInstanceID_Handle(int handle, uint id) { }

	private static void UpdateInstanceID_Handle_Injected(nint _unity_self, int handle, uint id) { }

	public void UpdateInstanceMask(int handle, uint mask) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::UpdateInstanceMask", HasExplicitThis = True)]
	private void UpdateInstanceMask_Handle(int handle, uint mask) { }

	private static void UpdateInstanceMask_Handle_Injected(nint _unity_self, int handle, uint mask) { }

	public void UpdateInstanceTransform(int handle, Matrix4x4 matrix) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::UpdateInstanceTransform", HasExplicitThis = True)]
	private void UpdateInstanceTransform_Handle(int handle, Matrix4x4 matrix) { }

	private static void UpdateInstanceTransform_Handle_Injected(nint _unity_self, int handle, in Matrix4x4 matrix) { }

}

