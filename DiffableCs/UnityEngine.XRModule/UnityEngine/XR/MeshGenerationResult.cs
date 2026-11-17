namespace UnityEngine.XR;

[NativeHeader("Modules/XR/Subsystems/Meshing/XRMeshBindings.h")]
[RequiredByNativeCode]
public struct MeshGenerationResult : IEquatable<T>
{
	[CompilerGenerated]
	private readonly MeshId <MeshId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Mesh <Mesh>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MeshCollider <MeshCollider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly MeshGenerationStatus <Status>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly MeshVertexAttributes <Attributes>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly ulong <Timestamp>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <Rotation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Vector3 <Scale>k__BackingField; //Field offset: 0x4C

	[NativeName("attributes")]
	public MeshVertexAttributes Attributes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	[NativeName("mesh")]
	public Mesh Mesh
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	[NativeName("meshCollider")]
	public MeshCollider MeshCollider
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	[NativeName("meshId")]
	public MeshId MeshId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
	}

	[NativeName("position")]
	public Vector3 Position
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
	}

	[NativeName("rotation")]
	public Quaternion Rotation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
	}

	[NativeName("scale")]
	public Vector3 Scale
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
	}

	[NativeName("status")]
	public MeshGenerationStatus Status
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(MeshGenerationResult other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public MeshVertexAttributes get_Attributes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Mesh get_Mesh() { }

	[CompilerGenerated]
	[IsReadOnly]
	public MeshCollider get_MeshCollider() { }

	[CompilerGenerated]
	[IsReadOnly]
	public MeshId get_MeshId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Quaternion get_Rotation() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_Scale() { }

	[CompilerGenerated]
	[IsReadOnly]
	public MeshGenerationStatus get_Status() { }

	public override int GetHashCode() { }

}

