namespace UnityEngine.TextCore.Text;

[ExcludeFromObjectFactory]
public abstract class TextAsset : ScriptableObject
{
	[SerializeField]
	internal string m_Version; //Field offset: 0x18
	internal EntityId m_EntityId; //Field offset: 0x20
	internal int m_HashCode; //Field offset: 0x28
	[FormerlySerializedAs("material")]
	[SerializeField]
	internal Material m_Material; //Field offset: 0x30
	internal int m_MaterialHashCode; //Field offset: 0x38

	public EntityId entityId
	{
		 get { } //Length: 80
	}

	public int hashCode
	{
		 get { } //Length: 48
		 set { } //Length: 8
	}

	[Obsolete("Use entityId instead.")]
	public int instanceID
	{
		 get { } //Length: 20
	}

	public Material material
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int materialHashCode
	{
		 get { } //Length: 152
		 set { } //Length: 8
	}

	public string version
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	protected TextAsset() { }

	public EntityId get_entityId() { }

	public int get_hashCode() { }

	public int get_instanceID() { }

	public Material get_material() { }

	public int get_materialHashCode() { }

	public string get_version() { }

	internal virtual void OnDestroy() { }

	public void set_hashCode(int value) { }

	public void set_material(Material value) { }

	public void set_materialHashCode(int value) { }

	internal void set_version(string value) { }

}

