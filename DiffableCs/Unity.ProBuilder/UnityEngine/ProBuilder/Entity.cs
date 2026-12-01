namespace UnityEngine.ProBuilder;

internal sealed class Entity : MonoBehaviour
{
	private const string k_HelpUrl = null; //Field offset: 0x0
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

