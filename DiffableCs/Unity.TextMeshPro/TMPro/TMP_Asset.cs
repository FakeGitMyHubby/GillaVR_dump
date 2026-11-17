namespace TMPro;

public abstract class TMP_Asset : ScriptableObject
{
	[SerializeField]
	internal string m_Version; //Field offset: 0x18
	internal EntityId m_EntityId; //Field offset: 0x20
	internal int m_InstanceID; //Field offset: 0x28
	internal int m_HashCode; //Field offset: 0x2C
	[SerializeField]
	internal FaceInfo m_FaceInfo; //Field offset: 0x30
	[FormerlySerializedAs("material")]
	[SerializeField]
	internal Material m_Material; //Field offset: 0x90
	internal int m_MaterialHashCode; //Field offset: 0x98

	public EntityId entityId
	{
		 get { } //Length: 80
	}

	public FaceInfo faceInfo
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	public int hashCode
	{
		 get { } //Length: 124
		 set { } //Length: 8
	}

	[Obsolete("instanceID is obsolete, use entityId instead. This will be removed in a future version.", True)]
	public int instanceID
	{
		 get { } //Length: 40
	}

	public Material material
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int materialHashCode
	{
		 get { } //Length: 200
		 set { } //Length: 8
	}

	public string version
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	protected TMP_Asset() { }

	public EntityId get_entityId() { }

	public FaceInfo get_faceInfo() { }

	public int get_hashCode() { }

	public int get_instanceID() { }

	public Material get_material() { }

	public int get_materialHashCode() { }

	public string get_version() { }

	public void set_faceInfo(FaceInfo value) { }

	public void set_hashCode(int value) { }

	public void set_material(Material value) { }

	public void set_materialHashCode(int value) { }

	internal void set_version(string value) { }

}

