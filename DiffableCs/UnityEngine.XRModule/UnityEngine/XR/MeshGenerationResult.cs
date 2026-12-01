namespace UnityEngine.XR;

public struct MeshGenerationResult : T
{
	private readonly MeshId <MeshId>k__BackingField; //Field offset: 0x0
	private readonly Mesh <Mesh>k__BackingField; //Field offset: 0x10
	private readonly MeshCollider <MeshCollider>k__BackingField; //Field offset: 0x18
	private readonly MeshGenerationStatus <Status>k__BackingField; //Field offset: 0x20
	private readonly MeshVertexAttributes <Attributes>k__BackingField; //Field offset: 0x24
	private readonly ulong <Timestamp>k__BackingField; //Field offset: 0x28
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	private readonly Quaternion <Rotation>k__BackingField; //Field offset: 0x3C
	private readonly Vector3 <Scale>k__BackingField; //Field offset: 0x4C

	public MeshVertexAttributes Attributes
	{
		 get { } //Length: 8
	}

	public Mesh Mesh
	{
		 get { } //Length: 8
	}

	public MeshCollider MeshCollider
	{
		 get { } //Length: 8
	}

	public MeshId MeshId
	{
		 get { } //Length: 12
	}

	public Vector3 Position
	{
		 get { } //Length: 12
	}

	public Quaternion Rotation
	{
		 get { } //Length: 12
	}

	public Vector3 Scale
	{
		 get { } //Length: 12
	}

	public MeshGenerationStatus Status
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(MeshGenerationResult other) { }

	public MeshVertexAttributes get_Attributes() { }

	public Mesh get_Mesh() { }

	public MeshCollider get_MeshCollider() { }

	public MeshId get_MeshId() { }

	public Vector3 get_Position() { }

	public Quaternion get_Rotation() { }

	public Vector3 get_Scale() { }

	public MeshGenerationStatus get_Status() { }

	public override int GetHashCode() { }

}

