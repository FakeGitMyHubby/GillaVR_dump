namespace UnityEngine.ProBuilder;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.probuilder@latest")]
internal sealed class Entity : MonoBehaviour
{
	private const string k_HelpUrl = null; //Field offset: 0x0
	[FormerlySerializedAs("_entityType")]
	[HideInInspector]
	[SerializeField]
	private EntityType m_EntityType; //Field offset: 0x20

	public EntityType entityType
	{
		 get { } //Length: 8
	}

	public Entity() { }

	public void Awake() { }

	public EntityType get_entityType() { }

	public void SetEntity(EntityType t) { }

}

